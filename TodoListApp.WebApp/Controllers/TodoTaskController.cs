using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures.Enums;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;

public class TodoTaskController : Controller
{
    private readonly int pageSize = 10;

    private readonly ITodoTaskWebApiService todoTaskWebApiService;

    private readonly ITodoListWebApiService todoListWebApiService;

    public TodoTaskController(ITodoTaskWebApiService todoTaskWebApiService, ITodoListWebApiService todoListWebApiService)
    {
        this.todoTaskWebApiService = todoTaskWebApiService;
        this.todoListWebApiService = todoListWebApiService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    [Route("TodoList/{id:long}/AddTodoTask")]
    public async Task<IActionResult> AddTodoTask(long id, [FromQuery] string returnUrl = "/")
    {
        var foundTodoList = await this.todoListWebApiService.GetByIdAsync(id);

        if (!foundTodoList.IsSuccess)
        {
            return this.StatusCode(foundTodoList.StatusCode);
        }

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        return await Task.FromResult(this.View("AddTodoTask", new TodoTaskModel()
        {
            TodoListId = id,
            StatusId = (int)TaskStatusId.NotStarted,
            CreatedDate = DateTime.Now,
        }));
    }

    [HttpPost]
    [Route("TodoList/{id:long}/AddTodoTask")]
    public async Task<IActionResult> AddTodoTask(long id, [FromForm] TodoTaskModel todoTaskModel)
    {
        var foundTodoList = await this.todoListWebApiService.GetByIdAsync(id);

        if (!foundTodoList.IsSuccess)
        {
            return this.StatusCode(foundTodoList.StatusCode);
        }

        if (!this.ModelState.IsValid)
        {
            return this.View("AddTodoTask", todoTaskModel);
        }

        var result = await this.todoTaskWebApiService.AddAsync(todoTaskModel.MapTodoTask());

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.View("AddTodoTask", todoTaskModel);
        }

        return this.RedirectToAction("Details", "TodoList", new object[] { id });
    }

    [HttpGet]
    [Route("TodoTask/Delete/{id:long}")]
    public async Task<IActionResult> Delete(long id, [FromQuery] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        return this.View("Delete", (result.Value!.MapTodoTaskModel(), returnUrl));
    }

    [HttpPost]
    [Route("TodoTask/Delete/{id:long}")]
    public async Task<IActionResult> DeleteRequest(long id, [FromQuery] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrl);
    }
}
