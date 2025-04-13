using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;
public class TodoTaskCommentController : Controller
{
    private readonly ITodoTaskCommentWebApiService todoTaskCommentWebApiService;

    private readonly ITodoTaskWebApiService todoTaskWebApiService;

    public TodoTaskCommentController(ITodoTaskCommentWebApiService todoTaskCommentWebApiService, ITodoTaskWebApiService todoTaskWebApiService)
    {
        this.todoTaskCommentWebApiService = todoTaskCommentWebApiService;
        this.todoTaskWebApiService = todoTaskWebApiService;
    }

    [HttpPost]
    [Authorize]
    [Route("TodoTask/{taskId:long}/AddComment")]
    public async Task<IActionResult> AddComment(long taskId, [FromForm] TodoTaskCommentModel todoTaskCommentModel, string returnUrl = "/")
    {
        ArgumentNullException.ThrowIfNull(todoTaskCommentModel);

        var foundTodoTask = await this.todoTaskWebApiService.GetByIdAsync(taskId);

        if (!foundTodoTask.IsSuccess)
        {
            return this.StatusCode(foundTodoTask.StatusCode);
        }

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        todoTaskCommentModel.TaskId = taskId;
        var result = await this.todoTaskCommentWebApiService.AddAsync(todoTaskCommentModel.MapToTodoTaskComment());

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

    [HttpGet]
    [Authorize]
    [Route("TodoTaskComment/Edit/{id:long}")]
    public async Task<IActionResult> EditComment(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskCommentWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
        return this.View("Edit", result.Value!.MapToTodoTaskCommentModel());
    }

    [HttpPost]
    [Authorize]
    [Route("TodoTaskComment/Edit/{id:long}")]
    public async Task<IActionResult> EditComment(long id, [FromForm] TodoTaskCommentModel todoTaskCommentModel, string returnUrl = "/")
    {
        todoTaskCommentModel.Id = id;
        var result = await this.todoTaskCommentWebApiService.UpdateAsync(todoTaskCommentModel.MapToTodoTaskComment());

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

    [HttpGet]
    [Authorize]
    [Route("TodoTaskComment/Delete/{id:long}")]
    public async Task<IActionResult> DeleteComment(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskCommentWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
        return this.View("Delete", result.Value!.MapToTodoTaskCommentModel());
    }

    [HttpPost]
    [Authorize]
    [Route("TodoTaskComment/Delete/{id:long}")]
    public async Task<IActionResult> DeleteCommentRequest(long id, string returnUrl = "/")
    {
        var result = await this.todoTaskCommentWebApiService.DeleteAsync(id);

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
