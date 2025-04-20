using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;
public class AccountController : Controller
{
    private readonly IHttpContextAccessor httpContextAccessor;

    private readonly JwtHandler jwtHandler;

    private readonly UserManager<AppUser> userManager;

    private readonly IEmailSender emailSender;

    private readonly ILogger<AccountController> logger;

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

    [Authorize]
    public new async Task<IActionResult> SignOut()
    {
        this.httpContextAccessor.HttpContext!.Response.Cookies.Delete("jwt");
        this.logger.LogInformation("User by id {Id} logged out.", this.User.GetId() ?? 0);
        return await Task.FromResult(this.RedirectToAction("SignIn"));
    }

    [HttpGet]
    public async Task<IActionResult> SignIn()
    {
        return await Task.FromResult(this.View("Login", new UserSignInModel()));
    }

    [HttpPost]
    public async Task<IActionResult> SignIn([FromForm] UserSignInModel userSignInModel)
    {
        if (!this.ModelState.IsValid)
        {
            this.logger.LogWarning("Sign-in attempt failed due to invalid model state.");
            return this.View("Login", userSignInModel);
        }

        var foundUser = await this.userManager.FindByNameAsync(userSignInModel.UserName);
        if (foundUser == null)
        {
            this.logger.LogWarning("Sign-in attempt failed. User not found: {UserName}.", userSignInModel.UserName);
            this.ModelState.AddModelError(string.Empty, $"User not found by name '{userSignInModel.UserName}'.");
            return this.View("Login", new UserSignInModel());
        }

        var result = await this.userManager.CheckPasswordAsync(foundUser, userSignInModel.Password);
        if (!result)
        {
            this.logger.LogWarning("Sign-in attempt failed. Incorrect password for user: {UserName}.", userSignInModel.UserName);
            this.ModelState.AddModelError(string.Empty, "Incorrect password!");
            return this.View("Login", new UserSignInModel());
        }

        var token = await this.jwtHandler.CreateTokenAsync(foundUser);
        this.HttpContext.Response.Cookies.Append("jwt", token);

        this.logger.LogInformation("User signed in successfully. User ID: {UserId}. Token generated: {Token}", foundUser.Id, token);

        return this.RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> SignUp()
    {
        return await Task.FromResult(this.View("Register", new UserRegistrationModel()));
    }

    [HttpPost]
    public async Task<IActionResult> SignUp([FromForm] UserRegistrationModel userRegistrationModel)
    {
        if (!this.ModelState.IsValid)
        {
            this.logger.LogWarning("Sign-up attempt failed due to invalid model state.");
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
            this.logger.LogError("User creation failed for email: {Email}. Errors: {Errors}",
                userRegistrationModel.Email,
                string.Join(", ", registrationResult.Errors.Select(e => e.Description)));

            foreach (var error in registrationResult.Errors)
            {
                this.ModelState.AddModelError(error.Code, error.Description);
            }

            return this.View("Register", userRegistrationModel);
        }

        var addedToRole = await this.userManager.AddToRoleAsync(newUser, "User");
        if (!addedToRole.Succeeded)
        {
            this.logger.LogError("Role assignment failed for user with email: {Email}. Errors: {Errors}",
                userRegistrationModel.Email,
                string.Join(", ", addedToRole.Errors.Select(e => e.Description)));

            foreach (var error in addedToRole.Errors)
            {
                this.ModelState.AddModelError(error.Code, error.Description);
            }

            return this.View("Register", userRegistrationModel);
        }

        var token = await this.jwtHandler.CreateTokenAsync(newUser);
        this.HttpContext.Response.Cookies.Append("jwt", token);

        this.logger.LogInformation("User signed up successfully. User ID: {UserId}, Email: {Email}.", newUser.Id, newUser.Email);

        return this.RedirectToAction("Index", "Home");
    }


    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return this.View("ForgotPassword");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordModel forgotPasswordModel)
    {
        ArgumentNullException.ThrowIfNull(forgotPasswordModel);

        if (!this.ModelState.IsValid)
        {
            this.logger.LogWarning("Forgot password attempt failed due to invalid model state.");
            return this.View("ForgotPassword", forgotPasswordModel);
        }

        var user = await this.userManager.FindByEmailAsync(forgotPasswordModel.Email);
        if (user == null)
        {
            this.logger.LogWarning("Forgot password attempt failed. User not found by email: {Email}.", forgotPasswordModel.Email);
            this.ModelState.AddModelError(string.Empty, $"User not found by email '{forgotPasswordModel.Email}'.");
            return this.View("ForgotPassword", new ForgotPasswordModel());
        }

        var token = await this.userManager.GeneratePasswordResetTokenAsync(user);
        var callback = this.Url.Action("ResetPassword", "Account", new { token, email = user.Email }, this.Request.Scheme);

        this.logger.LogInformation("Password reset token generated for user with email: {Email}.", user.Email);

        await this.emailSender.SendEmailAsync(forgotPasswordModel.Email, "TodoListApp password reset", callback);

        this.logger.LogInformation("Password reset email sent to: {Email}.", forgotPasswordModel.Email);

        return this.RedirectToAction("ForgotPasswordConfirmation");
    }


    [HttpGet]
    public IActionResult ForgotPasswordConfirmation()
    {
        return this.View("ForgotPasswordConfirmation");
    }

    [HttpGet]
    public IActionResult ResetPassword(string token, string email)
    {
        var model = new ResetPasswordModel { Token = token, Email = email };
        return this.View("ResetPassword", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordModel resetPasswordModel)
    {
        if (!this.ModelState.IsValid)
        {
            this.logger.LogWarning("Reset password attempt failed due to invalid model state.");
            return this.View("ResetPassword", resetPasswordModel);
        }

        var user = await this.userManager.FindByEmailAsync(resetPasswordModel.Email);
        if (user == null)
        {
            this.logger.LogWarning("Reset password attempt failed. User not found by email: {Email}.", resetPasswordModel.Email);
            this.ModelState.AddModelError(string.Empty, $"User not found by email '{resetPasswordModel.Email}'.");
            return this.View("ResetPassword", resetPasswordModel);
        }

        var resetPassResult = await this.userManager.ResetPasswordAsync(user, resetPasswordModel.Token, resetPasswordModel.Password);
        if (!resetPassResult.Succeeded)
        {
            this.logger.LogError("Reset password attempt failed for user with email: {Email}. Errors: {Errors}",
                resetPasswordModel.Email,
                string.Join(", ", resetPassResult.Errors.Select(e => e.Description)));

            foreach (var error in resetPassResult.Errors)
            {
                _ = this.ModelState.TryAddModelError(error.Code, error.Description);
            }

            return this.View("ResetPassword", resetPasswordModel);
        }

        this.logger.LogInformation("Password reset successfully for user with email: {Email}.", resetPasswordModel.Email);

        return this.RedirectToAction("ResetPasswordConfirmation");
    }


    [HttpGet]
    public IActionResult ResetPasswordConfirmation()
    {
        return this.View("ResetPasswordConfirmation");
    }
}
