using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Authorization.Constants;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Constants;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for handling operations related to to-do Lists.
/// </summary>
[Route("TodoList")]
public class TodoListController : Controller
{
    private readonly int pageSize = 10;
    private readonly ITodoListWebApiService todoListWebApiService;
    private readonly ITodoTaskWebApiService todoTaskWebApiService;
    private readonly IAuthorizationService authorizationService;
    private readonly UserManager<AppUser> userManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListWebApiService">Service for to-do list API operations.</param>
    /// <param name="todoTaskWebApiService">Service for to-do task API operations.</param>
    /// <param name="authorizationService">Service for authorization checks.</param>
    /// <param name="userManager">User manager for handling identity-related user operations.</param>
    public TodoListController(
        ITodoListWebApiService todoListWebApiService,
        ITodoTaskWebApiService todoTaskWebApiService,
        IAuthorizationService authorizationService,
        UserManager<AppUser> userManager)
    {
        this.todoListWebApiService = todoListWebApiService;
        this.todoTaskWebApiService = todoTaskWebApiService;
        this.authorizationService = authorizationService;
        this.userManager = userManager;
    }

    /// <summary>
    /// Displays a paginated list of all to-do lists.
    /// </summary>
    /// <param name="page">The page number to retrieve (defaults to 1).</param>
    /// <returns>The view displaying a paged list of to-do lists.</returns>
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int page = 1)
    {
        if (!this.ModelState.IsValid)
        {
            return this.StatusCode(400);
        }

        var result = await this.todoListWebApiService.GetAtPageAsync(page, this.pageSize);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.View(new TodoListsIndexPageViewModel()
        {
            PagedTodoLists = result.Value!.MapTo(t => t.MapToTodoListModel()).Items,
            PagingInfo = new PagingInfoModel()
            {
                Page = result.Value!.Page,
                PageSize = this.pageSize,
                TotalCount = result.Value.TotalCount,
                HasNextPage = result.Value.HasNextPage,
                HasPreviousPage = result.Value.HasPreviousPage,
                TotalPages = result.Value.Pages,
            },
        });
    }

    /// <summary>
    /// Displays a paginated list of to-do lists belonging to a specific user.
    /// </summary>
    /// <param name="userId">The ID of the user whose to-do lists should be retrieved.</param>
    /// <param name="page">The page number to retrieve (defaults to 1).</param>
    /// <returns>The view showing the to-do lists of the specified user.</returns>
    [HttpGet]
    [Route("OfUser/{userId:long}")]
    [Authorize]
    public async Task<IActionResult> UserTodoLists(long userId, [FromQuery] int page = 1)
    {
        if (!this.ModelState.IsValid)
        {
            return this.StatusCode(400);
        }

        var result = await this.todoListWebApiService.GetAllOfUserByIdPaginatedAsync(userId, page, this.pageSize);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var user = await this.userManager.GetUserById(userId);

        if (user == null)
        {
            this.TempData["Error"] = "User not found!";
            return this.NotFound();
        }

        return this.View("OfUser", new TodoListsOfUserViewModel()
        {
            PagedTodoLists = result.Value!.MapTo(t => t.MapToTodoListModel()).Items,
            PagingInfo = new PagingInfoModel()
            {
                Page = result.Value!.Page,
                PageSize = this.pageSize,
                TotalCount = result.Value.TotalCount,
                HasNextPage = result.Value.HasNextPage,
                HasPreviousPage = result.Value.HasPreviousPage,
                TotalPages = result.Value.Pages,
            },
            User = user,
        });
    }

    [HttpGet]
    [Route("Create")]
    [Authorize]
    public async Task<IActionResult> Create(Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return await Task.FromResult(this.View("Create", new TodoListModel()));
    }

    /// <summary>
    /// Handles the submission of the create to-do list form.
    /// </summary>
    /// <param name="todoListModel">The to-do list model to be created.</param>
    /// <param name="returnUrl">The URL to return to after the operation (optional).</param>
    /// <returns>A redirect to the Index page if successful, otherwise returns the Create view with validation errors.</returns>
    [HttpPost]
    [Route("Create")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] TodoListModel todoListModel, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        this.ViewData["returnUrlReferal"] = returnUrlRes;

        if (!this.ModelState.IsValid)
        {
            return this.View("Create", todoListModel);
        }

        var result = await this.todoListWebApiService.AddAsync(todoListModel.MapToTodoList());

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.View("Create", todoListModel);
        }

        return this.RedirectToAction("Index");
    }

    /// <summary>
    /// Displays the edit form for an existing to-do list by ID.
    /// </summary>
    /// <param name="id">The ID of the to-do list to be edited.</param>
    /// <param name="returnUrl">The URL to return to after the operation (optional).</param>
    /// <returns>The Edit view populated with the to-do list data if found and authorized; otherwise, returns an error or forbidden result.</returns>
    [HttpGet]
    [Authorize]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoList,
            Policies.MustBeOwnerOfTodoList,
            Policies.MustBeEditorOfTodoList))
        {
            this.TempData["Error"] = "You are not authorized to view this page!";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return await Task.FromResult(this.View("Edit", todoList.MapToTodoListModel()));
    }

    /// <summary>
    /// Handles the submission of the edit to-do list form.
    /// </summary>
    /// <param name="todoListModel">The updated to-do list model.</param>
    /// <param name="returnUrl">The URL to return to after the operation (optional).</param>
    /// <returns>A redirect to the provided return URL if successful; otherwise, redisplays the Edit view with validation errors.</returns>
    [HttpPost]
    [Authorize]
    [Route("Edit/{id:long}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromForm] TodoListModel todoListModel, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        ParamValidation.ValidateModelNotNull(todoListModel);

        if (todoListModel.Id == null)
        {
            this.ModelState.AddModelError("Todo List must contain id!", "Todo List does not contain id value!");
        }

        if (!this.ModelState.IsValid)
        {
            this.ViewData["returnUrlReferal"] = returnUrlRes;
            return this.View("Edit", todoListModel);
        }

        var result = await this.todoListWebApiService.UpdateAsync(todoListModel.MapToTodoList());

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Displays the delete confirmation view for a to-do list by ID.
    /// </summary>
    /// <param name="id">The ID of the to-do list to be deleted.</param>
    /// <param name="returnUrl">The URL to return to after the operation (optional).</param>
    /// <returns>The Delete view if the to-do list is found and the user is authorized; otherwise, an error or forbidden result.</returns>
    [HttpGet]
    [Authorize]
    [Route("Delete/{id:long}")]
    public async Task<IActionResult> Delete(long id, [FromQuery] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoList,
            Policies.MustBeOwnerOfTodoList))
        {
            this.TempData["Error"] = "You are not authorized to view this page!";
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return await Task.FromResult(this.View("Delete", todoList.MapToTodoListModel()));
    }

    /// <summary>
    /// Handles the deletion of a to-do list by its ID.
    /// </summary>
    /// <param name="id">The ID of the to-do list to delete.</param>
    /// <param name="returnUrl">The URL to redirect to after the operation (optional).</param>
    /// <returns>
    /// A redirect to the provided return URL if successful; otherwise, an error status code or redirect with validation failure.
    /// </returns>
    [HttpPost]
    [Authorize]
    [Route("Delete/{id:long}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRequest(long id, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.DeleteAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Displays the details of a specific to-do list and its associated tasks.
    /// </summary>
    /// <param name="id">The ID of the to-do list.</param>
    /// <param name="returnUrl">The URL to return to after viewing details (optional).</param>
    /// <param name="page">The page number of the paginated tasks list (default is 1).</param>
    /// <returns>
    /// The Details view populated with to-do list data and its paginated tasks. Returns an error or redirect on failure.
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

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        var tasksResult = await this.todoTaskWebApiService.GetAllTodoTasksOfTodoListByIdPaginatedAsync(id, page, this.pageSize);

        if (tasksResult.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(tasksResult.StatusCode);
        }

        var todoTaskPaginated = tasksResult.Value!;
        todoList.Tasks = todoTaskPaginated.Items;

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        this.ViewData["taskAssigneesFullNames"] = await this.userManager.GetFullNamesOfUsersByIds(
            todoTaskPaginated.Items.
            Select(t => t.AssigneeId ?? 0).
            Where(id => id != 0));

        return this.View("Details", new TodoListDetailViewModel()
        {
            TodoList = todoList.MapToTodoListModel(),
            PagingInfoForTasks = new PagingInfoModel()
            {
                HasNextPage = todoTaskPaginated.HasNextPage,
                HasPreviousPage = todoTaskPaginated.HasPreviousPage,
                Page = todoTaskPaginated.Page,
                PageSize = todoTaskPaginated.PageLength,
                TotalCount = todoTaskPaginated.TotalCount,
                TotalPages = todoTaskPaginated.Pages,
            },
        });
    }

    /// <summary>
    /// Displays the list of editors and available users for a given to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list.</param>
    /// <param name="userName">Optional username filter for searching users and editors.</param>
    /// <param name="returnUrl">The URL to redirect to after the operation (optional).</param>
    /// <param name="pageEditors">The current page number for paginated editors list (default is 1).</param>
    /// <param name="pageUsers">The current page number for paginated users list (default is 1).</param>
    /// <returns>
    /// The Editors view containing both the list of current editors and users eligible to be added as editors.
    /// Returns an error or redirect if the request fails or the user is unauthorized.
    /// </returns>
    [HttpGet]
    [Route("{id:long}/Editors")]
    [Authorize]
    public async Task<IActionResult> Editors(long id, string? userName = "", [FromQuery] Uri? returnUrl = null, int pageEditors = 1, int pageUsers = 1)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoList,
            Policies.MustBeOwnerOfTodoList,
            Policies.MustBeEditorOfTodoList))
        {
            this.TempData["Error"] = "You are not authorized to view this page!";
            return this.Forbid();
        }

        var editorsResult = await this.todoListWebApiService.GetEditorsOfTodoListByIdAsync(id);

        if (editorsResult.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            return this.StatusCode(editorsResult.StatusCode);
        }

        var editorsIds = editorsResult.Value!;

        var editors = await this.userManager.GetUsersByUserNameAndByUserIdsPagedAsync(
            this.pageSize,
            pageEditors,
            userName ?? string.Empty,
            editorsIds);

        var excludedEditorsTodoListOwnerAndAdmins = editorsIds.ToList();
        excludedEditorsTodoListOwnerAndAdmins.Add(todoList.AuthorId);
        excludedEditorsTodoListOwnerAndAdmins.AddRange(
            (await this.userManager.GetUsersInRoleAsync(Roles.Admin)).Select(u => u.Id));

        var users = await this.userManager.GetUsersByUserNameAndExcludeUsersByUserIdsPagedAsync(
            this.pageSize,
            pageUsers,
            userName ?? string.Empty,
            excludedEditorsTodoListOwnerAndAdmins.ToArray() ?? Array.Empty<long>());

        this.ViewData["returnUrlReferal"] = returnUrlRes;
        return this.View("Editors", new TodoListEditorsViewModel()
        {
            TodoListId = id,
            UserName = userName ?? string.Empty,
            Editors = editors.Items,
            EditorsPagingInfo = new PagingInfoModel()
            {
                Page = editors.Page,
                PageSize = this.pageSize,
                TotalCount = editors.TotalCount,
                HasNextPage = editors.HasNextPage,
                HasPreviousPage = editors.HasPreviousPage,
                TotalPages = editors.Pages,
            },
            Users = users.Items,
            UsersPagingInfo = new PagingInfoModel()
            {
                Page = users.Page,
                PageSize = this.pageSize,
                TotalCount = users.TotalCount,
                HasNextPage = users.HasNextPage,
                HasPreviousPage = users.HasPreviousPage,
                TotalPages = users.Pages,
            },
        });
    }

    /// <summary>
    /// Adds a user as an editor to the specified to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list.</param>
    /// <param name="userId">The ID of the user to add as an editor.</param>
    /// <param name="returnUrl">The URL to redirect to after the operation (optional).</param>
    /// <returns>
    /// Redirects to the specified return URL on success or error.
    /// Returns an HTTP status code if the request fails with a non-validation error.
    /// </returns>
    [HttpPost]
    [Route("{id:long}/Editors/Add/{userId:long}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEditor(long id, long userId, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.AddEditorToTodoListAsync(id, userId);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }
        }

        return this.Redirect(returnUrlRes);
    }

    /// <summary>
    /// Removes a user from the editors of the specified to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list.</param>
    /// <param name="userId">The ID of the user to remove from the editors.</param>
    /// <param name="returnUrl">The URL to redirect to after the operation (optional).</param>
    /// <returns>
    /// Redirects to the specified return URL on success or error.
    /// Returns an HTTP status code if the request fails with a non-validation error.
    /// If the user attempts to remove themselves, returns an error and redirects.
    /// </returns>
    [HttpPost]
    [Route("{id:long}/Editors/Remove/{userId:long}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveEditor(long id, long userId, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrlRes);
        }

        if (userId == (this.User.GetId() ?? 0))
        {
            this.TempData["Error"] = "User cannot remove himself from editors!";
            return this.Redirect(returnUrlRes);
        }

        var result = await this.todoListWebApiService.RemoveEditorFromTodoListAsync(id, userId);

        if (result.Failed)
        {
            this.TempData["Error"] = result.ErrorDescription ?? "An error has occurred.";
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }
        }

        return this.Redirect(returnUrlRes);
    }
}
