using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ITodoListWebApiService _todoListWebApiService;

    public HomeController(ILogger<HomeController> logger, ITodoListWebApiService todoListWebApiService)
    {
        _logger = logger;
        this._todoListWebApiService = todoListWebApiService;
    }

    public async Task<IActionResult> Index()
    {
        await this._todoListWebApiService.AddAsync(new TodoList()
        {
            Title = "s",
            Description = "xcxc",
        });

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
