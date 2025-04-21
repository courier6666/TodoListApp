using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;

[Route("TodoTaskComment")]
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
    [Route("/TodoTask/{taskId:long}/AddComment")]
    [Authorize]
    public async Task<IActionResult> AddComment(long taskId, [FromForm] TodoTaskCommentModel todoTaskCommentModel, [FromForm] Uri? returnUrl)
    {
        ArgumentNullException.ThrowIfNull(todoTaskCommentModel);

        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        var foundTodoTask = await this.todoTaskWebApiService.GetByIdAsync(taskId);

        if (!foundTodoTask.IsSuccess)
        {
            this.TempData["Error"] = foundTodoTask.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(foundTodoTask.StatusCode);
        }

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        todoTaskCommentModel.TaskId = taskId;
        todoTaskCommentModel.AuthorId = this.HttpContext.User.GetId() ?? 0;
        var result = await this.todoTaskCommentWebApiService.AddAsync(todoTaskCommentModel.MapToTodoTaskComment());

        if (result.Failed)
        {
            this.TempData["Error"] = foundTodoTask.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    [HttpGet]
    [Route("/TodoTaskComment/Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> EditComment(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskCommentWebApiService.GetByIdWithTodoTaskAndListAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var todoTaskComment = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoTaskComment,
            Policies.MustBeOwnerOfTodoTaskComment,
            Policies.MustBeEditorOfTodoTaskComment))
        {
            this.TempData["Error"] = "You are not authorized to update this comment.";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return this.View("Edit", todoTaskComment.MapToTodoTaskCommentModel());
    }

    [HttpPost]
    [Route("/TodoTaskComment/Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> EditComment(long id, [FromForm] TodoTaskCommentModel todoTaskCommentModel, [FromForm] Uri? returnUrl)
    {
        ArgumentNullException.ThrowIfNull(todoTaskCommentModel);

        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            this.ViewData["returnUrlReferal"] = returnUrlRes;
            return this.View("Edit", todoTaskCommentModel);
        }

        todoTaskCommentModel.Id = id;
        var result = await this.todoTaskCommentWebApiService.UpdateAsync(todoTaskCommentModel.MapToTodoTaskComment());

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    [HttpGet]
    [Route("/TodoTaskComment/Delete/{id:long}")]
    [Authorize]
    public async Task<IActionResult> DeleteComment(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskCommentWebApiService.GetByIdWithTodoTaskAndListAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var todoTaskComment = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoTaskComment,
            Policies.MustBeOwnerOfTodoTaskComment,
            Policies.MustBeEditorOfTodoTaskComment))
        {
            this.TempData["Error"] = "You are not authorized to delete this comment.";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return this.View("Delete", todoTaskComment.MapToTodoTaskCommentModel());
    }

    [HttpPost]
    [Route("/TodoTaskComment/Delete/{id:long}")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteCommentRequest(long id, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            this.TempData["Error"] = "An error has occurred. Id or return url is not valid!";
            return this.BadRequest();
        }

        var result = await this.todoTaskCommentWebApiService.DeleteAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }
}
