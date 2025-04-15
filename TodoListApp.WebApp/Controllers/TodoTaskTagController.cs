using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Authorization.Constants;

namespace TodoListApp.WebApp.Controllers
{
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
        [Route("TodoTask/{taskId:long}/Tags")]
        public async Task<IActionResult> TaskTags(long taskId, string returnUrl = "/")
        {
            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrl);
            }

            var assignedTagsResult = await this.todoTaskTagWebApiService.GetAssignedTagsForTaskAsync(taskId);

            if (!assignedTagsResult.IsSuccess)
            {
                return this.StatusCode(assignedTagsResult.StatusCode);
            }

            var unassignedTagsResult = await this.todoTaskTagWebApiService.GetUnassignedTagsForTaskAsync(taskId);

            if (!unassignedTagsResult.IsSuccess)
            {
                return this.StatusCode(unassignedTagsResult.StatusCode);
            }

            this.ViewData["returnUrlReferal"] = returnUrl;
            return this.View("TaskTags", new TaskTagsViewModel()
            {
                AssignedTags = assignedTagsResult.Value!.Select(t => t.MapToTodoTaskTagModel()),
                UnassignedTags = unassignedTagsResult.Value!.Select(t => t.MapToTodoTaskTagModel()),
                TaskId = taskId,
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddExistingTagToTask(long taskId, long tagId, string returnUrl = "/")
        {
            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrl);
            }

            var result = await this.todoTaskTagWebApiService.AddExistingTagToTodoTaskAsync(tagId, taskId);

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

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> RemoveTagFromTask(long taskId, long tagId, string returnUrl = "/")
        {
            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrl);
            }

            var result = await this.todoTaskTagWebApiService.RemoveTagFromTodoTaskAsync(tagId, taskId);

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
        [Route("TodoTask/{taskId:long}/Tags/Create")]
        [Authorize]
        public async Task<IActionResult> AddNewTagToTask(long taskId, string returnUrl = "/")
        {
            if (!this.ModelState.IsValid)
            {
                return this.Redirect(returnUrl);
            }

            var result = await this.todoTaskWebApiService.GetByIdWithListAsync(taskId);

            if (result.Failed)
            {
                if (result.StatusCode != StatusCodes.Status400BadRequest)
                {
                    return this.StatusCode(result.StatusCode);
                }

                this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
                return this.StatusCode(result.StatusCode);
            }

            var todoTask = result.Value!;

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                todoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                return this.Forbid();
            }

            this.ViewData["returnUrlReferal"] = returnUrl;
            return this.View("CreateNewTag", (new TodoTaskTagModel(), taskId));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddNewTagToTaskRequest([FromForm] long taskId, [FromForm] TodoTaskTagModel tagModel, [FromForm] string returnUrl = "/")
        {
            this.ViewData["returnUrlReferal"] = returnUrl;
            if (!this.ModelState.IsValid)
            {
                return this.View("CreateNewTag", (tagModel, taskId));
            }

            var result = await this.todoTaskTagWebApiService.AddNewTagToTodoTaskAsync(tagModel.MapToTodoTaskTag(), taskId);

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
        [Route("TodoTaskTags")]
        public async Task<ActionResult<PagingInfo<TodoTaskTagModel>>> Get([FromQuery] int page, [FromQuery] int pageLength)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var pagedTags = await this.todoTaskTagWebApiService.GetAtPageAsync(page, pageLength);

            if (pagedTags.Failed)
            {
                return this.StatusCode(pagedTags.StatusCode);
            }

            return this.Ok(pagedTags.Value!.MapTo(t => t.MapToTodoTaskTagModel()));
        }
    }
}
