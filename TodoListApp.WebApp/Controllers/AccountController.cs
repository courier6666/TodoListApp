using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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

    public AccountController(
        IHttpContextAccessor httpContextAccessor,
        JwtHandler jwtHandler,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.jwtHandler = jwtHandler;
        this.userManager = userManager;
        this.signInManager = signInManager;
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
            return this.View("Login", new UserSignInModel());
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
}
