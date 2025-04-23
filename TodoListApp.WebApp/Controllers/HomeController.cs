using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// The default controller for handling home page and error views.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HomeController"/> class.
    /// </summary>
    public HomeController()
    {
    }

    /// <summary>
    /// Handles GET requests to the home page.
    /// </summary>
    /// <returns>The view for the home page.</returns>
    [HttpGet]
    public IActionResult Index()
    {
        return this.View();
    }

    /// <summary>
    /// Handles error responses by returning the error view along with diagnostic information.
    /// </summary>
    /// <returns>The view displaying error information including the current request ID.</returns>
    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}
