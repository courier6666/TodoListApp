using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

/// <summary>
/// Controller for managing to-do tasks, including search by tags, adding comments, and handling task operations.
/// </summary>
[Route("TodoTask")]
public class TodoTaskController : Controller
{
    private readonly int pageSize = 10;

    private readonly ITodoTaskWebApiService todoTaskWebApiService;

    private readonly ITodoListWebApiService todoListWebApiService;

    private readonly ITodoTaskSearchByTagWebApiService todoTaskSearchByTagWebApiService;

    private readonly ITodoTaskCommentWebApiService todoTaskCommentWebApiService;

    private readonly IAuthorizationService authorizationService;

    private readonly UserManager<AppUser> userManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    /// <param name="todoTaskWebApiService">The service for managing to-do tasks.</param>
    /// <param name="todoListWebApiService">The service for managing to-do lists.</param>
    /// <param name="todoTaskSearchByTagWebApiService">The service for searching to-do tasks by tag.</param>
    /// <param name="todoTaskCommentWebApiService">The service for managing to-do task comments.</param>
    /// <param name="authorizationService">The authorization service for user access control.</param>
    /// <param name="userManager">The user manager service for managing user accounts.</param>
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

    /// <summary>
    /// Displays a paginated list of to-do tasks, optionally filtered by title or tag.
    /// </summary>
    /// <param name="page">The page number to display. Defaults to 1.</param>
    /// <param name="prompt">An optional search prompt to filter tasks by title or tag.</param>
    /// <returns>A view displaying the list of to-do tasks, with pagination and search results.</returns>
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] string? prompt = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect("/");
        }

        Result<PagingInfo<TodoTask>> result;

        string resultLabel = string.Empty;

        if (prompt != null && prompt.StartsWith('#') && !prompt.Any(c => char.IsWhiteSpace(c)))
        {
            result = await this.todoTaskSearchByTagWebApiService.GetAllTodoTasksByTagNamePaginatedAsync(prompt[1..], page, this.pageSize);
            resultLabel = $"Tasks found by tag {prompt}.";
        }
        else
        {
            result = await this.todoTaskWebApiService.GetAllTodoTasksByTitlePaginatedAsync(prompt ?? string.Empty, page, this.pageSize);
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
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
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

    /// <summary>
    /// Displays a form to add a new to-do task to the specified to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list to which the task will be added.</param>
    /// <param name="returnUrl">An optional URL to redirect to after completing the task creation.</param>
    /// <returns>A view displaying the form to create a new to-do task.</returns>
    [HttpGet]
    [Route("/TodoList/{id:long}/AddTodoTask")]
    [Authorize]
    public async Task<IActionResult> AddTodoTask(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var foundTodoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            foundTodoList,
            Policies.MustBeOwnerOfTodoList,
            Policies.MustBeEditorOfTodoList))
        {
            this.TempData["Error"] = "You are not authorized to create a new task for this list.";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;

        return this.View("AddTodoTask", new TodoTaskModel()
        {
            TodoListId = id,
            StatusId = (int)TaskStatusId.NotStarted,
            CreatedDate = DateTime.Now,
        });
    }

    /// <summary>
    /// Handles the creation of a new to-do task for the specified to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list to which the task will be added.</param>
    /// <param name="todoTaskModel">The model containing the details of the new to-do task.</param>
    /// <param name="tagsAdded">An optional collection of tags to associate with the task.</param>
    /// <param name="returnUrl">An optional URL to redirect to after completing the task creation.</param>
    /// <returns>A redirect to the to-do list details page after successfully creating the task, or a view showing errors if any occur.</returns>
    [HttpPost]
    [Route("/TodoList/{id:long}/AddTodoTask")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTodoTask(long id, [FromForm] TodoTaskModel todoTaskModel, [FromForm] ICollection<TodoTaskTagModel>? tagsAdded = null, [FromForm] Uri? returnUrl = null)
    {
        ParamValidation.ValidateModelNotNull(todoTaskModel);

        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        todoTaskModel.Tags = tagsAdded;

        var foundTodoList = await this.todoListWebApiService.GetByIdAsync(id);

        if (!foundTodoList.IsSuccess)
        {
            this.TempData["Error"] = foundTodoList.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(foundTodoList.StatusCode);
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        if (!this.ModelState.IsValid)
        {
            return this.View("AddTodoTask", todoTaskModel);
        }

        var result = await this.todoTaskWebApiService.AddAsync(todoTaskModel.MapTodoTask());

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.View("AddTodoTask", todoTaskModel);
        }

        return this.RedirectToAction("Details", "TodoList", new { id, returnUrlRes });
    }

    /// <summary>
    /// Displays a confirmation page for deleting a to-do task.
    /// </summary>
    /// <param name="id">The ID of the to-do task to be deleted.</param>
    /// <param name="returnUrl">An optional URL to redirect to after the deletion is either confirmed or canceled.</param>
    /// <returns>A view that prompts the user to confirm the deletion of the to-do task.</returns>
    [HttpGet]
    [Route("Delete/{id:long}")]
    [Authorize]
    public async Task<IActionResult> Delete(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskWebApiService.GetByIdWithListAsync(id);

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
            this.TempData["Error"] = "You are not authorized to delete this task.";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return this.View("Delete", todoTask.MapTodoTaskModelOnly());
    }

    /// <summary>
    /// Handles the deletion of a to-do task after the user confirms the action.
    /// </summary>
    /// <param name="id">The ID of the to-do task to be deleted.</param>
    /// <param name="returnUrl">An optional URL to redirect to after the task has been deleted.</param>
    /// <returns>A redirect to the specified return URL after the task is successfully deleted, or an error view if the deletion fails.</returns>
    [HttpPost]
    [Route("Delete/{id:long}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRequest(long id, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskWebApiService.DeleteAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Displays a form to edit the details of an existing to-do task.
    /// </summary>
    /// <param name="id">The ID of the to-do task to be edited.</param>
    /// <param name="returnUrl">An optional URL to redirect to after the editing is completed.</param>
    /// <returns>A view displaying the form to edit the to-do task details.</returns>
    [HttpGet]
    [Route("Edit/{id:long}")]
    [Authorize]
    public async Task<IActionResult> Edit(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            this.ViewData["returnUrlReferal"] = returnUrlRes;
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskWebApiService.GetByIdWithListAsync(id);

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
            this.TempData["Error"] = "You are not authorized to edit this task.";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return this.View("Edit", todoTask.MapTodoTaskModelOnly());
    }

    /// <summary>
    /// Handles the submission of an edited to-do task.
    /// </summary>
    /// <param name="id">The ID of the to-do task to be edited.</param>
    /// <param name="todoTaskModel">The updated to-do task data.</param>
    /// <param name="returnUrl">An optional URL to redirect to after the editing process.</param>
    /// <returns>A redirect to the specified return URL after the task has been successfully edited, or the edit form with validation errors if any occur.</returns>
    [HttpPost]
    [Route("Edit/{id:long}")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(long id, [FromForm] TodoTaskModel todoTaskModel, [FromForm] Uri? returnUrl = null)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            this.ViewData["returnUrlReferal"] = returnUrlRes;
            return this.View("Edit", todoTaskModel);
        }

        var todoTask = todoTaskModel.MapTodoTask();
        todoTask.Id = id;

        var result = await this.todoTaskWebApiService.UpdateAsync(todoTask);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Displays a paginated list of assigned to-do tasks, optionally filtered by specified criteria.
    /// </summary>
    /// <param name="page">The page number to retrieve (default is 1).</param>
    /// <param name="todoTaskFilter">An optional filter for filtering the to-do tasks.</param>
    /// <returns>A view with a paginated list of assigned tasks, optionally filtered by the specified criteria.</returns>
    [HttpGet]
    [Route("Assigned")]
    public async Task<IActionResult> Assigned(int page = 1, [FromQuery] TodoTaskFilter? todoTaskFilter = null)
    {
        if (!this.ModelState.IsValid)
        {
            this.TempData["Error"] = "Task filter data is not valid!";
            return this.StatusCode(StatusCodes.Status400BadRequest);
        }

        var result = await this.todoTaskWebApiService.GetAllFilteredAssignedTasksPaginatedAsync(1, todoTaskFilter, page, this.pageSize);
        this.ViewData["isAssigned"] = true;
        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
                return this.StatusCode(result.StatusCode);
            }

            result = await this.todoTaskWebApiService.GetAllFilteredAssignedTasksPaginatedAsync(1, null, page, this.pageSize);

            if (result.Failed)
            {
                this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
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

    /// <summary>
    /// Displays the details of a specific to-do task, including paginated comments, assignee name, and edit permissions.
    /// </summary>
    /// <param name="id">The ID of the to-do task.</param>
    /// <param name="returnUrl">An optional URL to return to after viewing the details.</param>
    /// <param name="page">The page number for paginated comments. Defaults to 1.</param>
    /// <returns>
    /// Returns the <c>Details</c> view with the task, comments, assignee name, and paging info.
    /// Returns an error status code or redirect if the operation fails or the model state is invalid.
    /// </returns>
    [HttpGet]
    [Route("Details/{id:long}")]
    public async Task<IActionResult> Details(long id, [FromQuery] Uri? returnUrl = null, [FromQuery] int page = 1)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskWebApiService.GetByIdWithListAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var commentsResult = await this.todoTaskCommentWebApiService.GetAllCommentsForTaskPaginatedAsync(id, page, this.pageSize);

        if (commentsResult.Failed)
        {
            this.TempData["Error"] = commentsResult.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(commentsResult.StatusCode);
        }

        var todoTask = result.Value!;
        todoTask.Comments = commentsResult.Value!.Items;
        var comments = commentsResult.Value!;

        string assigneeName = await this.userManager.GetFullNameOfUserByIdAsync(todoTask.AssigneeId ?? 0);

        this.ViewData["returnUrlReferal"] = returnUrlRes;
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

    /// <summary>
    /// Starts work on an assigned to-do task by changing its status to "In Progress".
    /// </summary>
    /// <param name="taskId">The ID of the assigned to-do task to start.</param>
    /// <param name="returnUrl">An optional URL to return to after the action completes.</param>
    /// <returns>
    /// Redirects to the specified return URL on success or model validation failure.
    /// Returns an error status code if the task status update fails.
    /// </returns>
    [HttpPost]
    [Route("Assigned/{taskId:long}/Start")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartAssignedTask(long taskId, [FromForm] Uri? returnUrl = null)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskWebApiService.ChangeAssignedTaskStatusWithStatusIdAsync(taskId, (long)TaskStatusId.InProgress);
        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    [HttpPost]
    [Route("Assigned/{taskId:long}/Complete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteAssignedTask(long taskId, [FromForm] Uri? returnUrl = null)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoTaskWebApiService.ChangeAssignedTaskStatusWithStatusIdAsync(taskId, (long)TaskStatusId.Completed);
        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Resumes an assigned to-do task that has previously been marked as completed,
    /// changing its status back to "In Progress".
    /// </summary>
    /// <param name="taskId">The ID of the task to resume.</param>
    /// <param name="returnUrl">An optional return URL to redirect the user after the operation.</param>
    /// <returns>
    /// Returns a redirect to the return URL if the operation is successful or if the model state is invalid.
    /// Returns a <see cref="BadRequestResult"/> if the task is not currently completed.
    /// Returns an error <see cref="StatusCodeResult"/> if the task retrieval or status update fails.
    /// </returns>
    [HttpPost]
    [Route("Assigned/{taskId:long}/Resume")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResumeAssignedTask(long taskId, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var resultFoundTask = await this.todoTaskWebApiService.GetByIdAsync(taskId);
        if (resultFoundTask.Failed)
        {
            this.TempData["Error"] = resultFoundTask.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(resultFoundTask.StatusCode);
        }

        if (resultFoundTask.Value!.StatusId != (long)TaskStatusId.Completed)
        {
            this.TempData["Error"] = "Task is not completed!";
            return this.BadRequest();
        }

        var result = await this.todoTaskWebApiService.ChangeAssignedTaskStatusWithStatusIdAsync(taskId, (long)TaskStatusId.InProgress);
        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Displays a view for assigning a user to a specific to-do task.
    /// Allows filtering users by username and supports paging.
    /// </summary>
    /// <param name="taskId">The ID of the task for which to assign a user.</param>
    /// <param name="userName">Optional username filter for searching users.</param>
    /// <param name="returnUrl">Optional return URL to redirect back to after the operation.</param>
    /// <param name="page">The page number for user pagination. Defaults to 1.</param>
    /// <returns>
    /// Returns the "Assignee" view populated with task and user data if successful.
    /// Redirects to the return URL if the model state is invalid.
    /// Returns a status code response if an error occurs while retrieving the task.
    /// Returns a <see cref="ForbidResult"/> if the current user is not authorized to assign the task.
    /// </returns>
    [HttpGet]
    [Route("{taskId:long}/Assignee")]
    [Authorize]
    public async Task<IActionResult> Assign(long taskId, [FromQuery] string? userName = "", [FromQuery] Uri? returnUrl = null, [FromQuery] int page = 1)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var resultFoundTodoTask = await this.todoTaskWebApiService.GetByIdWithListAsync(taskId);
        if (resultFoundTodoTask.Failed)
        {
            this.TempData["Error"] = resultFoundTodoTask.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(resultFoundTodoTask.StatusCode);
        }

        TodoTask foundTodoTask = resultFoundTodoTask.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            foundTodoTask,
            Policies.MustBeOwnerOfTodoTask,
            Policies.MustBeEditorOfTodoTask))
        {
            this.TempData["Error"] = "You are not authorized to assign this task.";
            return this.Forbid();
        }

        AppUserModel? foundUser = await this.userManager.GetUserById(foundTodoTask.AssigneeId ?? 0);

        var users = await this.userManager.GetUsersByUserNamePagedAsync(this.pageSize, page, userName ?? string.Empty);

        this.ViewData["returnUrlReferal"] = returnUrlRes;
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
            UserName = userName ?? string.Empty,
            TaskId = taskId,
        });
    }

    /// <summary>
    /// Sets or updates the assignee of a specific to-do task.
    /// </summary>
    /// <param name="taskId">The ID of the task to assign a user to.</param>
    /// <param name="assigneeId">The ID of the user to assign to the task. Null to unassign.</param>
    /// <param name="returnUrl">
    /// Optional return URL to redirect back to after the operation. Passed as a URI via form.
    /// </param>
    /// <returns>
    /// Redirects to the provided return URL after assigning the task.
    /// Returns a <see cref="StatusCodeResult"/> if an error occurs during task retrieval or update.
    /// Returns a <see cref="ForbidResult"/> if the current user is not authorized to update the task.
    /// </returns>
    [HttpPost]
    [Route("{taskId:long}/Assignee")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetAssignee(long taskId, [FromForm] long? assigneeId = null, [FromForm] Uri? returnUrl = null)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var resultFoundTodoTask = await this.todoTaskWebApiService.GetByIdWithListAsync(taskId);
        if (resultFoundTodoTask.Failed)
        {
            this.TempData["Error"] = resultFoundTodoTask.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(resultFoundTodoTask.StatusCode);
        }

        TodoTask foundTodoTask = resultFoundTodoTask.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            foundTodoTask,
            Policies.MustBeOwnerOfTodoTask,
            Policies.MustBeEditorOfTodoTask))
        {
            this.TempData["Error"] = "You are not authorized to assign this task.";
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

        return this.Redirect(returnUrlRes);
    }
}
