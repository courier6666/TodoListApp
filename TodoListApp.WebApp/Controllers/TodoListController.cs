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

public class TodoListController : Controller
{
    private readonly int pageSize = 10;

    private readonly ITodoListWebApiService todoListWebApiService;

    private readonly ITodoTaskWebApiService todoTaskWebApiService;

    private readonly IAuthorizationService authorizationService;

    private readonly UserManager<AppUser> userManager;

    public TodoListController(ITodoListWebApiService todoListWebApiService, ITodoTaskWebApiService todoTaskWebApiService, IAuthorizationService authorizationService, UserManager<AppUser> userManager)
    {
        this.todoListWebApiService = todoListWebApiService;
        this.todoTaskWebApiService = todoTaskWebApiService;
        this.authorizationService = authorizationService;
        this.userManager = userManager;
    }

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

    [HttpGet]
    [Route("/TodoList/{userId:long}")]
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

    [HttpPost]
    [Route("Create")]
    [Authorize]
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

    [HttpPost]
    [Authorize]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit([FromForm] TodoListModel todoListModel, [FromForm] Uri? returnUrl)
    {
        var returnUrlRes = returnUrl.GetReturnUrlFromUri();

        ArgumentNullException.ThrowIfNull(todoListModel);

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

    [HttpPost]
    [Authorize]
    [Route("Delete/{id:long}")]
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

    [HttpGet]
    [Route("TodoList/{id:long}/Editors")]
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

    [HttpPost]
    [Route("TodoList/{id:long}/Editors/Add/{userId:long}")]
    [Authorize]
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

    [HttpPost]
    [Route("TodoList/{id:long}/Editors/Remove/{userId:long}")]
    [Authorize]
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
