using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller responsible for handling operations related to to-do task comments.
/// Provides functionality for adding, editing, and managing comments associated with to-do tasks.
/// </summary>
[Route("TodoTaskComment")]
public class TodoTaskCommentController : Controller
{
    private readonly ITodoTaskCommentWebApiService todoTaskCommentWebApiService;
    private readonly ITodoTaskWebApiService todoTaskWebApiService;
    private readonly IAuthorizationService authorizationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskCommentController"/> class.
    /// </summary>
    /// <param name="todoTaskCommentWebApiService">The service used to manage to-do task comments.</param>
    /// <param name="todoTaskWebApiService">The service used to retrieve to-do task details.</param>
    /// <param name="authorizationService">The authorization service used to validate user permissions.</param>
    public TodoTaskCommentController(ITodoTaskCommentWebApiService todoTaskCommentWebApiService, ITodoTaskWebApiService todoTaskWebApiService, IAuthorizationService authorizationService)
    {
        this.todoTaskCommentWebApiService = todoTaskCommentWebApiService;
        this.todoTaskWebApiService = todoTaskWebApiService;
        this.authorizationService = authorizationService;
    }

    /// <summary>
    /// Adds a new comment to the specified to-do task.
    /// </summary>
    /// <param name="taskId">The ID of the to-do task to which the comment is being added.</param>
    /// <param name="todoTaskCommentModel">The comment model containing the content of the comment.</param>
    /// <param name="returnUrl">The optional return URL to redirect the user after the operation.</param>
    /// <returns>
    /// Redirects to the specified return URL if successful or if the model is invalid.
    /// Returns a status code if the operation fails.
    /// </returns>
    [HttpPost]
    [Route("/TodoTask/{taskId:long}/AddComment")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(long taskId, [FromForm] TodoTaskCommentModel todoTaskCommentModel, [FromForm] Uri? returnUrl)
    {
        ParamValidation.ValidateModelNotNull(todoTaskCommentModel);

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

    /// <summary>
    /// Retrieves a specific comment for editing, verifying the user's authorization.
    /// </summary>
    /// <param name="id">The ID of the comment to be edited.</param>
    /// <param name="returnUrl">The optional return URL to redirect the user after viewing the edit form.</param>
    /// <returns>
    /// Returns the edit view with the comment data if the user is authorized.
    /// Otherwise, returns a forbidden result or an error status code.
    /// </returns>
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

    /// <summary>
    /// Updates an existing to-do task comment.
    /// </summary>
    /// <param name="id">The identifier of the comment to be updated.</param>
    /// <param name="todoTaskCommentModel">The updated comment model from the form.</param>
    /// <param name="returnUrl">The URL to return to after the update operation is complete.</param>
    /// <returns>
    /// A redirect to the return URL if the update is successful; otherwise, returns the edit view with validation messages or an error status code.
    /// </returns>
    [HttpPost]
    [Route("/TodoTaskComment/Edit/{id:long}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditComment(long id, [FromForm] TodoTaskCommentModel todoTaskCommentModel, [FromForm] Uri? returnUrl)
    {
        ParamValidation.ValidateModelNotNull(todoTaskCommentModel);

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

    /// <summary>
    /// Displays a confirmation view for deleting a to-do task comment.
    /// </summary>
    /// <param name="id">The identifier of the comment to be deleted.</param>
    /// <param name="returnUrl">The URL to return to after the delete operation is completed or canceled.</param>
    /// <returns>
    /// The delete confirmation view if the user is authorized; otherwise, a forbidden result or an error status code.
    /// </returns>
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

    /// <summary>
    /// Handles the deletion of a to-do task comment.
    /// </summary>
    /// <param name="id">The identifier of the comment to be deleted.</param>
    /// <param name="returnUrl">The URL to return to after the delete operation is complete.</param>
    /// <returns>
    /// A redirect to the return URL if the deletion is successful; otherwise, returns a bad request or error status code based on the failure.
    /// </returns>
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
