using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Controller for managing tags associated with to-do tasks.
    /// </summary>
    [Route("TodoTaskTag")]
    public class TodoTaskTagController : Controller
    {
        private readonly ITodoTaskTagWebApiService todoTaskTagWebApiService;

        private readonly ITodoTaskWebApiService todoTaskWebApiService;

        private readonly IAuthorizationService authorizationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskTagController"/> class.
        /// </summary>
        /// <param name="todoTaskTagWebApiService">Service to interact with the TodoTaskTag API.</param>
        /// <param name="todoTaskWebApiService">Service to interact with the TodoTask API.</param>
        /// <param name="authorizationService">Service to handle authorization checks.</param>
        public TodoTaskTagController(
            ITodoTaskTagWebApiService todoTaskTagWebApiService,
            ITodoTaskWebApiService todoTaskWebApiService,
            IAuthorizationService authorizationService)
        {
            this.todoTaskTagWebApiService = todoTaskTagWebApiService;
            this.todoTaskWebApiService = todoTaskWebApiService;
            this.authorizationService = authorizationService;
        }

        /// <summary>
        /// Retrieves and displays the tags assigned and unassigned to a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task.</param>
        /// <param name="returnUrl">The URL to return to after the action is completed.</param>
        /// <returns>Returns a view displaying assigned and unassigned tags for the specified to-do task.</returns>
        [HttpGet]
        [Route("/TodoTask/{taskId:long}/Tags")]
        public async Task<IActionResult> TaskTags(long taskId, [FromQuery] Uri? returnUrl)
        {
            var returnUrlRes = returnUrl.GetReturnUrlFromUri();

            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrlRes);
            }

            var assignedTagsResult = await this.todoTaskTagWebApiService.GetAssignedTagsForTaskAsync(taskId);

            if (!assignedTagsResult.IsSuccess)
            {
                this.TempData["Error"] = assignedTagsResult.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(assignedTagsResult.StatusCode);
            }

            var unassignedTagsResult = await this.todoTaskTagWebApiService.GetUnassignedTagsForTaskAsync(taskId);

            if (!unassignedTagsResult.IsSuccess)
            {
                this.TempData["Error"] = unassignedTagsResult.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(unassignedTagsResult.StatusCode);
            }

            this.ViewData["returnUrlReferal"] = returnUrlRes;
            return this.View("TaskTags", new TaskTagsViewModel()
            {
                AssignedTags = assignedTagsResult.Value!.Select(t => t.MapToTodoTaskTagModel()),
                UnassignedTags = unassignedTagsResult.Value!.Select(t => t.MapToTodoTaskTagModel()),
                TaskId = taskId,
            });
        }

        /// <summary>
        /// Adds an existing tag to a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task.</param>
        /// <param name="tagId">The ID of the tag to add to the to-do task.</param>
        /// <param name="returnUrl">The URL to return to after the action is completed.</param>
        /// <returns>Redirects to the return URL or an error message if the operation fails.</returns>
        [HttpPost("/TodoTask/AddExistingTag")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExistingTagToTask([FromForm] long taskId, [FromForm] long tagId, [FromForm] Uri? returnUrl)
        {
            var returnUrlRes = returnUrl.GetReturnUrlFromUri();

            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrlRes);
            }

            var result = await this.todoTaskTagWebApiService.AddExistingTagToTodoTaskAsync(tagId, taskId);

            if (result.Failed)
            {
                this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(result.StatusCode);
            }

            return this.Redirect(returnUrlRes);
        }

        /// <summary>
        /// Removes a tag from a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task.</param>
        /// <param name="tagId">The ID of the tag to remove from the to-do task.</param>
        /// <param name="returnUrl">The URL to return to after the action is completed.</param>
        /// <returns>Redirects to the return URL or an error message if the operation fails.</returns>
        [HttpPost("/TodoTask/RemoveTag")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveTagFromTask([FromForm] long taskId, [FromForm] long tagId, [FromForm] Uri? returnUrl)
        {
            var returnUrlRes = returnUrl.GetReturnUrlFromUri();

            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrlRes);
            }

            var result = await this.todoTaskTagWebApiService.RemoveTagFromTodoTaskAsync(tagId, taskId);

            if (result.Failed)
            {
                this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(result.StatusCode);
            }

            return this.Redirect(returnUrlRes);
        }

        /// <summary>
        /// Displays the page for adding a new tag to a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task.</param>
        /// <param name="returnUrl">The URL to return to after the action is completed.</param>
        /// <returns>Returns the view for creating a new tag for the specified to-do task.</returns>
        [HttpGet]
        [Route("/TodoTask/{taskId:long}/Tags/Create")]
        [Authorize]
        public async Task<IActionResult> AddNewTagToTask(long taskId, [FromQuery] Uri? returnUrl)
        {
            var returnUrlRes = returnUrl.GetReturnUrlFromUri();

            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrlRes);
            }

            var result = await this.todoTaskWebApiService.GetByIdWithListAsync(taskId);

            if (result.Failed)
            {
                this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(result.StatusCode);
            }

            var todoTask = result.Value!;

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                todoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                this.TempData["Error"] = "You are not authorized to create a new tag for this task.";
                return this.Forbid();
            }

            this.ViewData["returnUrlReferal"] = returnUrlRes;
            return this.View("CreateNewTag", (new TodoTaskTagModel(), taskId));
        }

        /// <summary>
        /// Adds a new tag to a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to which the tag will be added.</param>
        /// <param name="tagModel">The model representing the tag to be added.</param>
        /// <param name="returnUrl">The URL to return to after the action is completed.</param>
        /// <returns>Redirects to the return URL or displays an error message if the operation fails.</returns>
        [HttpPost("/TodoTask/AddNewTag")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNewTagToTaskRequest([FromForm] long taskId, [FromForm] TodoTaskTagModel tagModel, [FromForm] Uri? returnUrl)
        {
            var returnUrlRes = returnUrl.GetReturnUrlFromUri();

            this.ViewData["returnUrlReferal"] = returnUrlRes;
            if (!this.ModelState.IsValid)
            {
                return this.View("CreateNewTag", (tagModel, taskId));
            }

            var result = await this.todoTaskTagWebApiService.AddNewTagToTodoTaskAsync(tagModel.MapToTodoTaskTag(), taskId);

            if (result.Failed)
            {
                this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(result.StatusCode);
            }

            return this.Redirect(returnUrlRes);
        }

        /// <summary>
        /// Retrieves a paginated list of to-do task tags.
        /// </summary>
        /// <param name="page">The page number for the paginated list.</param>
        /// <param name="pageLength">The number of tags per page.</param>
        /// <returns>A paginated list of to-do task tags or an error message if the operation fails.</returns>
        [HttpGet]
        [Route("/TodoTaskTags")]
        public async Task<ActionResult<PagingInfo<TodoTaskTagModel>>> Get([FromQuery] int page, [FromQuery] int pageLength)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var pagedTags = await this.todoTaskTagWebApiService.GetAtPageAsync(page, pageLength);

            if (pagedTags.Failed)
            {
                this.TempData["Error"] = pagedTags.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(pagedTags.StatusCode);
            }

            return this.Ok(pagedTags.Value!.MapTo(t => t.MapToTodoTaskTagModel()));
        }
    }
}
