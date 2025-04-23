using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller responsible for handling user account-related actions such as sign-in, sign-out,
/// and managing authentication.
/// </summary>
public class AccountController : Controller
{
    private readonly IHttpContextAccessor httpContextAccessor;

    private readonly JwtHandler jwtHandler;

    private readonly UserManager<AppUser> userManager;

    private readonly IEmailSender emailSender;

    private readonly ILogger<AccountController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountController"/> class.
    /// </summary>
    /// <param name="httpContextAccessor">Provides access to the current HTTP context.</param>
    /// <param name="jwtHandler">Handles JWT token creation.</param>
    /// <param name="userManager">Manages user operations.</param>
    /// <param name="emailSender">Sends email notifications.</param>
    /// <param name="logger">Logs user activity and errors.</param>
    public AccountController(
        IHttpContextAccessor httpContextAccessor,
        JwtHandler jwtHandler,
        UserManager<AppUser> userManager,
        IEmailSender emailSender,
        ILogger<AccountController> logger)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.jwtHandler = jwtHandler;
        this.userManager = userManager;
        this.emailSender = emailSender;
        this.logger = logger;
    }

    /// <summary>
    /// Signs the user out by removing the JWT cookie and logs the user out action.
    /// </summary>
    /// <returns>A redirection to the "SignIn" action.</returns>
    [HttpGet]
    [Authorize]
    public new async Task<IActionResult> SignOut()
    {
        this.httpContextAccessor.HttpContext!.Response.Cookies.Delete("jwt");
        this.logger.LogGeneralInfo($"User by id {this.User.GetId() ?? 0} logged out.");
        return await Task.FromResult(this.RedirectToAction("SignIn"));
    }

    /// <summary>
    /// Displays the sign-in form for the user.
    /// </summary>
    /// <returns>The login view.</returns>
    [HttpGet]
    public async Task<IActionResult> SignIn()
    {
        return await Task.FromResult(this.View("Login", new UserSignInModel()));
    }

    /// <summary>
    /// Handles the sign-in process for the user. It validates the user input, checks the user's credentials,
    /// and creates a JWT token if the sign-in is successful.
    /// </summary>
    /// <param name="userSignInModel">The user sign-in model containing the username and password.</param>
    /// <returns>A view for the login form if validation fails, or redirects to the home page upon successful sign-in.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn([FromForm] UserSignInModel userSignInModel)
    {
        ParamValidation.ValidateModelNotNull(userSignInModel);

        if (!this.ModelState.IsValid)
        {
            this.logger.LogValidationFailed("Sign-in attempt failed due to invalid model state.");
            return this.View("Login", userSignInModel);
        }

        var foundUser = await this.userManager.FindByNameAsync(userSignInModel.UserName);
        if (foundUser == null)
        {
            this.logger.LogWarningDelegate($"Sign-in attempt failed. User not found: {userSignInModel.UserName}.");
            this.ModelState.AddModelError(string.Empty, $"User not found by name '{userSignInModel.UserName}'.");
            return this.View("Login", new UserSignInModel());
        }

        var result = await this.userManager.CheckPasswordAsync(foundUser, userSignInModel.Password);
        if (!result)
        {
            this.logger.LogWarningDelegate($"Sign-in attempt failed. Incorrect password for user: {userSignInModel.UserName}.");
            this.ModelState.AddModelError(string.Empty, "Incorrect password!");
            return this.View("Login", new UserSignInModel());
        }

        var token = await this.jwtHandler.CreateTokenAsync(foundUser);
        this.HttpContext.Response.Cookies.Append("jwt", token);

        this.logger.LogGeneralInfo($"User signed in successfully. User ID: {foundUser.Id}.");

        return this.RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Displays the user registration form for sign-up.
    /// </summary>
    /// <returns>The registration view to allow the user to create a new account.</returns>
    [HttpGet]
    public async Task<IActionResult> SignUp()
    {
        return await Task.FromResult(this.View("Register", new UserRegistrationModel()));
    }

    /// <summary>
    /// Handles the sign-up process for creating a new user account. It validates the user input, creates a new user,
    /// assigns the "User" role, and generates a JWT token upon successful registration.
    /// </summary>
    /// <param name="userRegistrationModel">The model containing the registration details, including first name, last name, email, and password.</param>
    /// <returns>A view for the registration form if validation fails or the user creation fails, or redirects to the home page upon successful registration.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp([FromForm] UserRegistrationModel userRegistrationModel)
    {
        ParamValidation.ValidateModelNotNull(userRegistrationModel);

        if (!this.ModelState.IsValid)
        {
            this.logger.LogValidationFailed(
                $"Sign-up attempt failed due to invalid model state. Errors: {string.Join(", ", this.GetModelStateErrors())}");

            return this.View("Register", userRegistrationModel);
        }

        var newUser = new AppUser()
        {
            FirstName = userRegistrationModel.FirstName,
            LastName = userRegistrationModel.LastName,
            Email = userRegistrationModel.Email,
            UserName = userRegistrationModel.Email,
        };

        var registrationResult = await this.userManager.CreateAsync(newUser, userRegistrationModel.ConfirmPassword);
        if (!registrationResult.Succeeded)
        {
            this.logger.LogErrorOccurred(
                $"User creation failed for email: {userRegistrationModel.Email}. Errors: {string.Join(", ", registrationResult.Errors.Select(e => e.Description))}");

            foreach (var error in registrationResult.Errors)
            {
                this.ModelState.AddModelError(error.Code, error.Description);
            }

            return this.View("Register", userRegistrationModel);
        }

        var addedToRole = await this.userManager.AddToRoleAsync(newUser, "User");
        if (!addedToRole.Succeeded)
        {
            this.logger.LogErrorOccurred(
                $"Role assignment failed for user with email: {userRegistrationModel.Email}. Errors: {string.Join(", ", registrationResult.Errors.Select(e => e.Description))}");

            foreach (var error in addedToRole.Errors)
            {
                this.ModelState.AddModelError(error.Code, error.Description);
            }

            return this.View("Register", userRegistrationModel);
        }

        var token = await this.jwtHandler.CreateTokenAsync(newUser);
        this.HttpContext.Response.Cookies.Append("jwt", token);

        this.logger.LogGeneralInfo($"Sign-in attempt failed. Incorrect password for user: {newUser.Email}.");
        return this.RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Displays the "Forgot Password" page where the user can request a password reset.
    /// </summary>
    /// <returns>The view for the forgot password page.</returns>
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return this.View("ForgotPassword");
    }

    /// <summary>
    /// Handles the forgot password process. It validates the model, checks if the user exists by email,
    /// generates a password reset token, and sends a reset link to the user's email.
    /// </summary>
    /// <param name="forgotPasswordModel">The model containing the email address for the password reset request.</param>
    /// <returns>A view for the forgot password page if validation fails or redirects to the confirmation page if successful.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordModel forgotPasswordModel)
    {
        ParamValidation.ValidateModelNotNull(forgotPasswordModel);

        if (!this.ModelState.IsValid)
        {
            this.logger.LogValidationFailed(
                $"Forgot password attempt failed due to invalid model state. Errors: {string.Join(", ", this.GetModelStateErrors())}");

            return this.View("ForgotPassword", forgotPasswordModel);
        }

        var user = await this.userManager.FindByEmailAsync(forgotPasswordModel.Email);
        if (user == null)
        {
            this.logger.LogWarningDelegate($"Forgot password attempt failed. User not found by email: {forgotPasswordModel.Email}.");
            this.ModelState.AddModelError(string.Empty, $"User not found by email '{forgotPasswordModel.Email}'.");
            return this.View("ForgotPassword", new ForgotPasswordModel());
        }

        var token = await this.userManager.GeneratePasswordResetTokenAsync(user);
        var callback = this.Url.Action("ResetPassword", "Account", new { token, email = user.Email }, this.Request.Scheme);

        this.logger.LogGeneralInfo($"Forgot password attempt failed. User not found by email: {user.Email}.");

        await this.emailSender.SendEmailAsync(forgotPasswordModel.Email, "TodoListApp password reset", callback);

        this.logger.LogGeneralInfo($"Forgot password attempt failed. User not found by email: {forgotPasswordModel.Email}.");

        return this.RedirectToAction("ForgotPasswordConfirmation");
    }

    /// <summary>
    /// Displays the confirmation page after the user has requested a password reset.
    /// </summary>
    /// <returns>The view for the forgot password confirmation page.</returns>
    [HttpGet]
    public IActionResult ForgotPasswordConfirmation()
    {
        return this.View("ForgotPasswordConfirmation");
    }

    /// <summary>
    /// Displays the reset password page with the reset token and email provided for resetting the password.
    /// </summary>
    /// <param name="token">The password reset token generated for the user.</param>
    /// <param name="email">The user's email address associated with the reset request.</param>
    /// <returns>The view for the reset password page with the model containing the token and email.</returns>
    [HttpGet]
    public IActionResult ResetPassword(string token, string email)
    {
        var model = new ResetPasswordModel { Token = token, Email = email };
        return this.View("ResetPassword", model);
    }

    /// <summary>
    /// Handles the reset password process. It validates the model, checks if the user exists by email,
    /// and attempts to reset the user's password using the provided reset token and new password.
    /// </summary>
    /// <param name="resetPasswordModel">The model containing the email, token, and new password for resetting the user's password.</param>
    /// <returns>A view for the reset password page if validation or reset fails, or redirects to the reset confirmation page if successful.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordModel resetPasswordModel)
    {
        ParamValidation.ValidateModelNotNull(resetPasswordModel);

        if (!this.ModelState.IsValid)
        {
            this.logger.LogValidationFailed($"Forgot password attempt failed due to invalid model state. Errors: {string.Join(", ", this.GetModelStateErrors())}");
            return this.View("ResetPassword", resetPasswordModel);
        }

        var user = await this.userManager.FindByEmailAsync(resetPasswordModel.Email);
        if (user == null)
        {
            this.logger.LogWarningDelegate($"Forgot password attempt failed. User not found by email: {resetPasswordModel.Email}.");
            this.ModelState.AddModelError(string.Empty, $"User not found by email '{resetPasswordModel.Email}'.");
            return this.View("ResetPassword", resetPasswordModel);
        }

        var resetPassResult = await this.userManager.ResetPasswordAsync(user, resetPasswordModel.Token, resetPasswordModel.Password);
        if (!resetPassResult.Succeeded)
        {
            this.logger.LogErrorOccurred(
                $"Reset password attempt failed for user with email: {resetPasswordModel.Email}. Errors: {string.Join(", ", resetPassResult.Errors.Select(e => e.Description))}");

            foreach (var error in resetPassResult.Errors)
            {
                _ = this.ModelState.TryAddModelError(error.Code, error.Description);
            }

            return this.View("ResetPassword", resetPasswordModel);
        }

        this.logger.LogGeneralInfo($"Forgot password attempt failed. User not found by email: {resetPasswordModel.Email}.");

        return this.RedirectToAction("ResetPasswordConfirmation");
    }

    /// <summary>
    /// Displays the confirmation page after the user has successfully reset their password.
    /// </summary>
    /// <returns>The view for the reset password confirmation page.</returns>
    [HttpGet]
    public IActionResult ResetPasswordConfirmation()
    {
        return this.View("ResetPasswordConfirmation");
    }
}
