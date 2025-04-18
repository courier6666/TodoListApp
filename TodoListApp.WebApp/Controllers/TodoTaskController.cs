using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures.Enums;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.Controllers;

public class TodoTaskController : Controller
{
    private readonly int pageSize = 10;

    private readonly ITodoTaskWebApiService todoTaskWebApiService;

    private readonly ITodoListWebApiService todoListWebApiService;

    private readonly ITodoTaskSearchByTagWebApiService todoTaskSearchByTagWebApiService;

    private readonly ITodoTaskCommentWebApiService todoTaskCommentWebApiService;

    private readonly IAuthorizationService authorizationService;

    private readonly UserManager<AppUser> userManager;

    public TodoTaskController(
        ITodoTaskWebApiService todoTaskWebApiService,
        ITodoListWebApiService todoListWebApiService,
        ITodoTaskSearchByTagWebApiService todoTaskSearchByTagWebApiService,
        ITodoTaskCommentWebApiService todoTaskCommentWebApiService,
        IAuthorizationService authorizationService,
        UserManager<AppUser> userManager)
    {
        this.todoTaskWebApiService = todoTaskWebApiService;
        this.todoListWebApiService = todoListWebApiService;
        this.todoTaskSearchByTagWebApiService = todoTaskSearchByTagWebApiService;
        this.todoTaskCommentWebApiService = todoTaskCommentWebApiService;
        this.authorizationService = authorizationService;
        this.userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] string? prompt = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect("/");
        }

        Result<PagingInfo<TodoTask>> result;

        string resultLabel = string.Empty;

        if (prompt != null && prompt.StartsWith("#", StringComparison.InvariantCulture) && !prompt.Any(c => char.IsWhiteSpace(c)))
        {
            result = await this.todoTaskSearchByTagWebApiService.GetAllTodoTasksByTagNamePaginatedAsync(prompt[1..], page, this.pageSize);
            resultLabel = $"Tasks found by tag {prompt}.";
        }
        else
        {
            result = await this.todoTaskWebApiService.GetAllTodoTasksByTitlePaginatedAsync(prompt, page, this.pageSize);
            if (!string.IsNullOrWhiteSpace(prompt))
            {
                resultLabel = $"Tasks found by title {prompt}.";
            }
            else
            {
                resultLabel = null!;
            }
        }

        if (result.Failed && result.StatusCode == StatusCodes.Status500InternalServerError)
        {
            return this.StatusCode(result.StatusCode);
        }

        this.ViewData["taskAssigneesFullNames"] = await this.userManager.GetFullNamesOfUsersByIds(
            result.Value!.Items.
            Select(t => t.AssigneeId ?? 0).
            Where(id => id != 0));

        return this.View("Index", new TodoTasksIndexPageViewModel()
        {
            PagedTodoTasks = result.Value?.Items.Select(t => t.MapTodoTaskModel()) ?? Enumerable.Empty<TodoTaskModel>(),
            PagingInfo = (result.Value != null) ? new PagingInfoModel()
            {
                Page = result.Value!.Page,
                PageSize = this.pageSize,
                TotalCount = result.Value.TotalCount,
                HasNextPage = result.Value.HasNextPage,
                HasPreviousPage = result.Value.HasPreviousPage,
                TotalPages = result.Value.Pages,
            }
            : null!,
            Prompt = prompt,
            SearchResultLabel = resultLabel,
        });
    }

    [HttpGet]
    [Route("TodoList/{id:long}/AddTodoTask")]
    [Authorize]
    public async Task<IActionResult> AddTodoTask(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            return this.StatusCode(result.StatusCode);
        }

        var foundTodoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            foundTodoList,
            Policies.MustBeOwnerOfTodoList,
            Policies.MustBeEditorOfTodoList))
        {
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrl;

        return await Task.FromResult(this.View("AddTodoTask", new TodoTaskModel()
        {
            TodoListId = id,
            StatusId = (int)TaskStatusId.NotStarted,
            CreatedDate = DateTime.Now,
        }));
    }

    [HttpPost]
    [Route("TodoList/{id:long}/AddTodoTask")]
    [Authorize]
    public async Task<IActionResult> AddTodoTask(long id, [FromForm] TodoTaskModel todoTaskModel, [FromForm] ICollection<TodoTaskTagModel>? tagsAdded = null, string returnUrl = "/")
    {
        ArgumentNullException.ThrowIfNull(todoTaskModel);

        todoTaskModel.Tags = tagsAdded;

        var foundTodoList = await this.todoListWebApiService.GetByIdAsync(id);

        if (!foundTodoList.IsSuccess)
        {
            return this.StatusCode(foundTodoList.StatusCode);
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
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

        return this.RedirectToAction("Details", "TodoList", new { id, returnUrl });
    }

    [HttpGet]
    [Route("TodoTask/Delete/{id:long}")]
    [Authorize]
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
        return this.View("Delete", todoTask.MapTodoTaskModelOnly());
    }

    [HttpPost]
    [Route("TodoTask/Delete/{id:long}")]
    [Authorize]
    public async Task<IActionResult> DeleteRequest(long id, [FromForm] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.DeleteAsync(id);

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
    [Route("TodoTask/Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> Edit(long id, [FromQuery] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            this.ViewData["returnUrlReferal"] = returnUrl;
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.GetByIdWithListAsync(id);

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
        return this.View("Edit", todoTask.MapTodoTaskModelOnly());
    }

    [HttpPost]
    [Route("TodoTask/Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> Edit(long id, [FromForm] TodoTaskModel todoTaskModel, [FromForm] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            this.ViewData["returnUrlReferal"] = returnUrl;
            return this.View("Edit", todoTaskModel);
        }

        var todoTask = todoTaskModel.MapTodoTask();
        todoTask.Id = id;

        var result = await this.todoTaskWebApiService.UpdateAsync(todoTask);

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
    [Route("TodoTask/Assigned")]
    public async Task<IActionResult> Assigned(int page = 1, [FromQuery] TodoTaskFilter? todoTaskFilter = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.StatusCode(StatusCodes.Status400BadRequest);
        }

        var result = await this.todoTaskWebApiService.GetAllFilteredAssignedTasksPaginatedAsync(1, todoTaskFilter, page, this.pageSize);
        this.ViewData["isAssigned"] = true;
        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            result = await this.todoTaskWebApiService.GetAllFilteredAssignedTasksPaginatedAsync(1, null, page, this.pageSize);

            if (result.Failed)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ViewData["taskAssigneesFullNames"] = await this.userManager.GetFullNamesOfUsersByIds(
                result.Value!.Items.
                Select(t => t.AssigneeId ?? 0).
                Where(id => id != 0));

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.View("Assigned", new AssignedTodoTasksPageViewModel()
            {
                PagedTodoTasks = result.Value!.Items.Select(t => t.MapTodoTaskModel()),
                PagingInfo = new PagingInfoModel()
                {
                    Page = result.Value.Page,
                    PageSize = result.Value.PageLength,
                    TotalCount = result.Value.TotalCount,
                    HasNextPage = result.Value.HasNextPage,
                    HasPreviousPage = result.Value.HasPreviousPage,
                    TotalPages = result.Value.Pages,
                },
                TodoTaskFilter = new TodoTaskFilter(),
            });
        }

        this.ViewData["taskAssigneesFullNames"] = await this.userManager.GetFullNamesOfUsersByIds(
            result.Value!.Items.
            Select(t => t.AssigneeId ?? 0).
            Where(id => id != 0));

        return this.View("Assigned", new AssignedTodoTasksPageViewModel()
        {
            PagedTodoTasks = result.Value!.Items.Select(t => t.MapTodoTaskModel()),
            PagingInfo = new PagingInfoModel()
            {
                Page = result.Value.Page,
                PageSize = result.Value.PageLength,
                TotalCount = result.Value.TotalCount,
                HasNextPage = result.Value.HasNextPage,
                HasPreviousPage = result.Value.HasPreviousPage,
                TotalPages = result.Value.Pages,
            },
            TodoTaskFilter = todoTaskFilter ?? new TodoTaskFilter(),
        });
    }

    [HttpGet]
    [Route("TodoTask/Details/{id:long}")]
    public async Task<IActionResult> Details(long id, [FromQuery] string returnUrl = "/", [FromQuery] int page = 1)
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.GetByIdWithListAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.StatusCode(result.StatusCode);
        }

        var commentsResult = await this.todoTaskCommentWebApiService.GetAllCommentsForTaskPaginatedAsync(id, page, this.pageSize);

        if (commentsResult.Failed)
        {
            if (commentsResult.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(commentsResult.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", commentsResult.ErrorDescription ?? string.Empty);
            return this.StatusCode(commentsResult.StatusCode);
        }

        var todoTask = result.Value!;
        todoTask.Comments = commentsResult.Value!.Items;
        var comments = commentsResult.Value!;

        string assigneeName = await this.userManager.GetFullNameOfUserByIdAsync(todoTask.AssigneeId ?? 0);

        this.ViewData["returnUrlReferal"] = returnUrl;
        this.ViewData["commentsUsersFullNames"] =
            await this.userManager.GetFullNamesOfUsersByIds(comments.Items.Select(c => c.AuthorId));

        this.ViewData["isAllowedToEditTask"] = await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoTask,
            Policies.MustBeEditorOfTodoTask,
            Policies.MustBeOwnerOfTodoTask);

        return this.View("Details", new TodoTaskDetailViewModel()
        {
            Task = todoTask.MapTodoTaskModel(),
            PagingInfoForComments = new PagingInfoModel()
            {
                HasNextPage = comments.HasNextPage,
                HasPreviousPage = comments.HasPreviousPage,
                Page = comments.Page,
                PageSize = comments.PageLength,
                TotalCount = comments.TotalCount,
                TotalPages = comments.Pages,
            },
            AssigneeFullName = assigneeName,
        });
    }

    [HttpPost]
    [Route("TodoTask/Assigned/{taskId:long}/Start")]
    [Authorize]
    public async Task<IActionResult> StartAssignedTask(long taskId, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.ChangeAssignedTaskStatusWithStatusIdAsync(taskId, (long)TaskStatusId.InProgress);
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
    [Route("TodoTask/Assigned/{taskId:long}/Complete")]
    [Authorize]
    public async Task<IActionResult> CompleteAssignedTask(long taskId, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoTaskWebApiService.ChangeAssignedTaskStatusWithStatusIdAsync(taskId, (long)TaskStatusId.Completed);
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
    [Route("TodoTask/Assigned/{taskId:long}/Resume")]
    [Authorize]
    public async Task<IActionResult> ResumeAssignedTask(long taskId, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var resultFoundTask = await this.todoTaskWebApiService.GetByIdAsync(taskId);
        if (resultFoundTask.Failed)
        {
            if (resultFoundTask.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(resultFoundTask.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", resultFoundTask.ErrorDescription ?? string.Empty);
            return this.StatusCode(resultFoundTask.StatusCode);
        }

        if (resultFoundTask.Value!.StatusId != (long)TaskStatusId.Completed)
        {
            return this.BadRequest();
        }

        var result = await this.todoTaskWebApiService.ChangeAssignedTaskStatusWithStatusIdAsync(taskId, (long)TaskStatusId.InProgress);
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
    [Route("TodoTask/{taskId:long}/Assignee")]
    [Authorize]
    public async Task<IActionResult> Assign(long taskId, [FromQuery] string userName = "", string returnUrl = "/", [FromQuery] int page = 1)
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var resultFoundTodoTask = await this.todoTaskWebApiService.GetByIdWithListAsync(taskId);
        if (resultFoundTodoTask.Failed)
        {
            if (resultFoundTodoTask.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(resultFoundTodoTask.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", resultFoundTodoTask.ErrorDescription ?? string.Empty);
            return this.StatusCode(resultFoundTodoTask.StatusCode);
        }

        TodoTask foundTodoTask = resultFoundTodoTask.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            foundTodoTask,
            Policies.MustBeOwnerOfTodoTask,
            Policies.MustBeEditorOfTodoTask))
        {
            return this.Forbid();
        }

        AppUserModel? foundUser = await this.userManager.GetUserById(foundTodoTask.AssigneeId ?? 0);

        var users = await this.userManager.GetUsersByUserNamePagedAsync(this.pageSize, page, userName);

        this.ViewData["returnUrlReferal"] = returnUrl;
        return this.View("Assignee", new TodoTaskAssigneeViewModel()
        {
            Assignee = foundUser,
            PagingInfoUsers = new PagingInfoModel()
            {
                HasNextPage = users.HasNextPage,
                HasPreviousPage = users.HasPreviousPage,
                Page = users.Page,
                PageSize = users.PageLength,
                TotalCount = users.TotalCount,
                TotalPages = users.Pages,
            },
            Users = users.Items,
            UserName = userName,
            TaskId = taskId,
        });
    }

    [HttpPost]
    [Route("TodoTask/{taskId:long}/Assignee")]
    [Authorize]
    public async Task<IActionResult> SetAssignee(long taskId, [FromForm] long? assigneeId = null, [FromForm] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var resultFoundTodoTask = await this.todoTaskWebApiService.GetByIdWithListAsync(taskId);
        if (resultFoundTodoTask.Failed)
        {
            if (resultFoundTodoTask.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(resultFoundTodoTask.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", resultFoundTodoTask.ErrorDescription ?? string.Empty);
            return this.StatusCode(resultFoundTodoTask.StatusCode);
        }

        TodoTask foundTodoTask = resultFoundTodoTask.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            foundTodoTask,
            Policies.MustBeOwnerOfTodoTask,
            Policies.MustBeEditorOfTodoTask))
        {
            return this.Forbid();
        }

        foundTodoTask.TodoList = null!;
        foundTodoTask.AssigneeId = assigneeId;

        var updateResult = await this.todoTaskWebApiService.UpdateAsync(foundTodoTask);

        if (updateResult.Failed)
        {
            if (updateResult.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(updateResult.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", updateResult.ErrorDescription ?? string.Empty);
            return this.StatusCode(updateResult.StatusCode);
        }

        return this.Redirect(returnUrl);
    }
}
