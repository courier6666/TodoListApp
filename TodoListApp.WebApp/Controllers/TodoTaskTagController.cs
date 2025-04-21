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
    [Route("TodoTaskTag")]
    public class TodoTaskTagController : Controller
    {
        private readonly ITodoTaskTagWebApiService todoTaskTagWebApiService;

        private readonly ITodoTaskWebApiService todoTaskWebApiService;

        private readonly IAuthorizationService authorizationService;

        public TodoTaskTagController(ITodoTaskTagWebApiService todoTaskTagWebApiService, ITodoTaskWebApiService todoTaskWebApiService, IAuthorizationService authorizationService)
        {
            this.todoTaskTagWebApiService = todoTaskTagWebApiService;
            this.todoTaskWebApiService = todoTaskWebApiService;
            this.authorizationService = authorizationService;
        }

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

        [HttpPost("/TodoTask/AddExistingTag")]
        [Authorize]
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

        [HttpPost("/TodoTask/RemoveTag")]
        [Authorize]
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

        [HttpPost("/TodoTask/AddNewTag")]
        [Authorize]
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
