using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures;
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

    private readonly int pageSize = 10;

    public async Task<IActionResult> Index([FromQuery] int page = 1)
    {
        var result = await this.todoListWebApiService.GetAtPageAsync(page, this.pageSize);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        return View(new TodoListsIndexPageViewModel()
        {
            PagedTodoLists = result.Value.MapTo<TodoList, TodoListModel>(t => new TodoListModel()
            {
                Id = t.Id,
                Description = t.Description,
                Title = t.Title,
            }).Items,
            PagingInfo = new PagingInfoModel()
            {
                Page = result.Value.Page,
                PageSize = pageSize,
                TotalCount = result.Value.TotalCount,
                HasNextPage = result.Value.HasNextPage,
                HasPreviousPage = result.Value.HasPreviousPage,
                TotalPages = result.Value.Pages,
            }
        });
    }

    public async Task<IActionResult> Create()
    {
        return await Task.FromResult(this.View("Create", new TodoListModel()));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] TodoListModel todoListModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Create", todoListModel);
        }

        var result = await this.todoListWebApiService.AddAsync(new TodoList()
        {
            Id = todoListModel.Id,
            Description = todoListModel.Description,
            Title = todoListModel.Title,
        });

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
        }

        return this.RedirectToAction("Index");
    }

    [HttpGet]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value;

        if (todoList is null)
        {
            return this.StatusCode(StatusCodes.Status404NotFound);
        }

        return await Task.FromResult(this.View("Edit", new TodoListModel()
        {
            Id = todoList.Id,
            Title = todoList.Description,
            Description = todoList.Description,
        }));
    }

    [HttpPost]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit([FromForm] TodoListModel todoListModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", todoListModel);
        }

        var result = await this.todoListWebApiService.UpdateAsync(new TodoList()
        {
            Id = todoListModel.Id,
            Description = todoListModel.Description,
            Title = todoListModel.Title,
        });

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
        }

        return this.RedirectToAction("Index");
    }

    [HttpGet]
    [Route("Delete/{id:long}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value;

        if (todoList is null)
        {
            return this.StatusCode(StatusCodes.Status404NotFound);
        }

        return await Task.FromResult(this.View("Delete", new TodoListModel()
        {
            Id = todoList.Id,
            Title = todoList.Description,
            Description = todoList.Description,
        }));
    }

    [HttpPost]
    [Route("Delete/{id:long}")]
    public async Task<IActionResult> Delete([FromForm] TodoListModel todoListModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", todoListModel);
        }

        var result = await this.todoListWebApiService.DeleteAsync(todoListModel.Id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
        }

        return this.RedirectToAction("Index");
    }
}
