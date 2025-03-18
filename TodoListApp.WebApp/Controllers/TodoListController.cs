using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.Controllers;

[Route("[controller]")]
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

        return this.View(new TodoListsIndexPageViewModel()
        {
            PagedTodoLists = result.Value!.MapTo(t => t.MapToTodoListModel()).Items,
            PagingInfo = new PagingInfoModel()
            {
                Page = result.Value!.Page,
                PageSize = this.pageSize,
                TotalCount = result.Value.TotalCount,
                HasNextPage = result.Value.HasNextPage,
                HasPreviousPage = result.Value.HasPreviousPage,
                TotalPages = result.Value.Pages,
            },
        });
    }

    [Route("Create")]
    public async Task<IActionResult> Create()
    {
        return await Task.FromResult(this.View("Create", new TodoListModel()));
    }

    [HttpPost]
    [Route("Create")]
    public async Task<IActionResult> Create([FromForm] TodoListModel todoListModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Create", todoListModel);
        }

        var result = await this.todoListWebApiService.AddAsync(todoListModel.MapToTodoList());

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.View("Create", todoListModel);
        }

        return this.RedirectToAction("Index");
    }

    [HttpGet]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit(long id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Index");
        }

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

        return await Task.FromResult(this.View("Edit", todoList.MapToTodoListModel()));
    }

    [HttpPost]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit([FromForm] TodoListModel todoListModel)
    {
        ArgumentNullException.ThrowIfNull(todoListModel);

        if (todoListModel.Id == null)
        {
            this.ModelState.AddModelError("Todo List must contain id!", "Todo List does not contain id value!");
        }

        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", todoListModel);
        }

        var result = await this.todoListWebApiService.UpdateAsync(todoListModel.MapToTodoList());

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
    public async Task<IActionResult> Delete(long id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Index");
        }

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

        return await Task.FromResult(this.View("Delete", todoList.MapToTodoListModel()));
    }

    [HttpPost]
    [Route("Delete/{id:long}")]
    public async Task<IActionResult> Delete([FromForm] TodoListModel todoListModel)
    {
        ArgumentNullException.ThrowIfNull(todoListModel);

        if (todoListModel.Id == null)
        {
            this.ModelState.AddModelError("Todo List must contain id!", "Todo List does not contain id value!");
        }

        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", todoListModel);
        }

        var result = await this.todoListWebApiService.DeleteAsync(todoListModel.Id!.Value);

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
    [Route("Details/{id:long}")]
    public async Task<IActionResult> Details(long id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Index");
        }

        var result = await this.todoListWebApiService.GetByIdWithTasksAsync(id);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value;

        if (todoList is null)
        {
            return this.StatusCode(StatusCodes.Status404NotFound);
        }

        return await Task.FromResult(this.View("Details", todoList.MapToTodoListModel()));
    }
}
