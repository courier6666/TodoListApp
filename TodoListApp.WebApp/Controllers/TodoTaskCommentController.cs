using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;
public class TodoTaskCommentController : Controller
{
    private readonly ITodoTaskCommentWebApiService todoTaskCommentWebApiService;

    private readonly ITodoTaskWebApiService todoTaskWebApiService;

    private readonly IAuthorizationService authorizationService;

    public TodoTaskCommentController(ITodoTaskCommentWebApiService todoTaskCommentWebApiService, ITodoTaskWebApiService todoTaskWebApiService, IAuthorizationService authorizationService)
    {
        this.todoTaskCommentWebApiService = todoTaskCommentWebApiService;
        this.todoTaskWebApiService = todoTaskWebApiService;
        this.authorizationService = authorizationService;
    }

    [HttpPost]
    [Route("TodoTask/{taskId:long}/AddComment")]
    [Authorize]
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
        todoTaskCommentModel.AuthorId = this.HttpContext.User.GetId() ?? 0;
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
    [Route("TodoTaskComment/Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> EditComment(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskCommentWebApiService.GetByIdWithTodoTaskAndListAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        var todoTaskComment = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoTaskComment,
            Policies.MustBeOwnerOfTodoTaskComment,
            Policies.MustBeEditorOfTodoTaskComment))
        {
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
        return this.View("Edit", todoTaskComment.MapToTodoTaskCommentModel());
    }

    [HttpPost]
    [Route("TodoTaskComment/Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> EditComment(long id, [FromForm] TodoTaskCommentModel todoTaskCommentModel, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", todoTaskCommentModel);
        }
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
    [Route("TodoTaskComment/Delete/{id:long}")]
    [Authorize]
    public async Task<IActionResult> DeleteComment(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskCommentWebApiService.GetByIdWithTodoTaskAndListAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        var todoTaskComment = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoTaskComment,
            Policies.MustBeOwnerOfTodoTaskComment,
            Policies.MustBeEditorOfTodoTaskComment))
        {
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
        return this.View("Delete", todoTaskComment.MapToTodoTaskCommentModel());
    }

    [HttpPost]
    [Route("TodoTaskComment/Delete/{id:long}")]
    [Authorize]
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
