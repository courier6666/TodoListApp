using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;
public class AccountController : Controller
{
    private readonly IHttpContextAccessor httpContextAccessor;

    private readonly JwtHandler jwtHandler;

    private readonly UserManager<AppUser> userManager;

    private readonly SignInManager<AppUser> signInManager;

    private readonly IEmailSender emailSender;

    public AccountController(
        IHttpContextAccessor httpContextAccessor,
        JwtHandler jwtHandler,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        IEmailSender emailSender)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.jwtHandler = jwtHandler;
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.emailSender = emailSender;
    }

    [Authorize]
    public new async Task<IActionResult> SignOut()
    {
        this.httpContextAccessor.HttpContext!.Response.Cookies.Delete("jwt");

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
            return this.View("Login", userSignInModel);
        }

        var foundUser = await this.userManager.FindByNameAsync(userSignInModel.UserName);
        if (foundUser == null)
        {
            this.ModelState.AddModelError(string.Empty, $"User not found by wname '{userSignInModel.UserName}'.");
            return this.View("Login", new UserSignInModel());
        }

        var result = await this.userManager.CheckPasswordAsync(foundUser, userSignInModel.Password);

        if (!result)
        {
            this.ModelState.AddModelError(string.Empty, $"Incorrect password!");
            return this.View("Login", new UserSignInModel());
        }

        var token = await this.jwtHandler.CreateTokenAsync(foundUser);
        this.HttpContext.Response.Cookies.Append("jwt", token);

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
        var addedToRole = await this.userManager.AddToRoleAsync(newUser, "User");

        if (!addedToRole.Succeeded)
        {
            foreach (var error in addedToRole.Errors)
            {
                this.ModelState.AddModelError(error.Code, error.Description);
            }

            return this.View("Register", userRegistrationModel);
        }

        if (!registrationResult.Succeeded)
        {
            foreach (var error in registrationResult.Errors)
            {
                this.ModelState.AddModelError(error.Code, error.Description);
            }

            return this.View("Register", userRegistrationModel);
        }

        var token = await this.jwtHandler.CreateTokenAsync(newUser);
        this.HttpContext.Response.Cookies.Append("jwt", token);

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
            return this.View("ForgotPassword", forgotPasswordModel);
        }

        var user = await this.userManager.FindByEmailAsync(forgotPasswordModel.Email);
        if (user == null)
        {
            this.ModelState.AddModelError(string.Empty, $"User not found by email '{forgotPasswordModel.Email}'.");
            return this.View("ForgotPassword", new ForgotPasswordModel());
        }

        var token = await this.userManager.GeneratePasswordResetTokenAsync(user);
        var callback = this.Url.Action("ResetPassword", "Account", new { token, email = user.Email }, this.Request.Scheme);

        await this.emailSender.SendEmailAsync(forgotPasswordModel.Email, "TodoListApp password reset", callback);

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
            return this.View("ResetPassword", resetPasswordModel);
        }

        var user = await this.userManager.FindByEmailAsync(resetPasswordModel.Email);
        if (user == null)
        {
            this.ModelState.AddModelError(string.Empty, $"User not found by email '{resetPasswordModel.Email}'.");
            return this.View("ResetPassword", resetPasswordModel);
        }

        var resetPassResult = await this.userManager.ResetPasswordAsync(user, resetPasswordModel.Token, resetPasswordModel.Password);
        if (!resetPassResult.Succeeded)
        {
            foreach (var error in resetPassResult.Errors)
            {
                _ = this.ModelState.TryAddModelError(error.Code, error.Description);
            }

            return this.View("ResetPassword", resetPasswordModel);
        }

        return this.RedirectToAction("ResetPasswordConfirmation");
    }

    [HttpGet]
    public IActionResult ResetPasswordConfirmation()
    {
        return this.View("ResetPasswordConfirmation");
    }
}
