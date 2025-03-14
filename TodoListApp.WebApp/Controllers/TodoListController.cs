using Microsoft.AspNetCore.Mvc;
using TodoListApp.Shared;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.Controllers;
public class TodoListController : Controller
{
    private readonly ITodoListWebApiService todoListWebApiService;
    public TodoListController(ITodoListWebApiService todoListWebApiService)
    {
        this.todoListWebApiService = todoListWebApiService;
    }

    private int PageSize = 10;

    public async Task<IActionResult> Index([FromQuery] int page)
    {
        var result = await this.todoListWebApiService.GetAtPage(page, this.PageSize);
        
        return View(new TodoListsIndexPageViewModel()
        {
            PagedTodoLists = result.Value.MapTo<TodoList, TodoListModel>(t => new TodoListModel()
            {
                Id = t.Id,
                Description = t.Description,
                Title = t.Title,
            })
        });
    }
}
