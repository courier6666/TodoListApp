using System.Xml.Linq;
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
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.Controllers;

[Route("[controller]")]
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
            return this.StatusCode(result.StatusCode);
        }

        var user = await this.userManager.GetUserById(userId);

        if (user == null)
        {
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
            User = user
        });
    }

    [Route("Create")]
    [Authorize]
    public async Task<IActionResult> Create(string returnUrl = "/")
    {
        this.ViewData["returnUrlReferal"] = returnUrl;
        return await Task.FromResult(this.View("Create", new TodoListModel()));
    }

    [HttpPost]
    [Route("Create")]
    [Authorize]
    public async Task<IActionResult> Create([FromForm] TodoListModel todoListModel, string returnUrl = "/")
    {
        this.ViewData["returnUrlReferal"] = returnUrl;

        if (!this.ModelState.IsValid)
        {
            return this.View("Create", todoListModel);
        }

        var result = await this.todoListWebApiService.AddAsync(todoListModel.MapToTodoList());

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
            return this.View("Create", todoListModel);
        }

        return this.RedirectToAction("Index");
    }

    [HttpGet]
    [Authorize]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoList,
            Policies.MustBeOwnerOfTodoList,
            Policies.MustBeEditorOfTodoList))
        {
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
        return await Task.FromResult(this.View("Edit", todoList.MapToTodoListModel()));
    }

    [HttpPost]
    [Authorize]
    [Route("Edit/{id:long}")]
    public async Task<IActionResult> Edit([FromForm] TodoListModel todoListModel, [FromForm] string returnUrl = "/")
    {
        ArgumentNullException.ThrowIfNull(todoListModel);

        if (todoListModel.Id == null)
        {
            this.ModelState.AddModelError("Todo List must contain id!", "Todo List does not contain id value!");
        }

        if (!this.ModelState.IsValid)
        {
            return this.View("Edit", todoListModel);
        }

        var result = await this.todoListWebApiService.UpdateAsync(todoListModel.MapToTodoList());

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
        }

        return this.Redirect(returnUrl);
    }

    [HttpGet]
    [Authorize]
    [Route("Delete/{id:long}")]
    public async Task<IActionResult> Delete(long id, string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        if (!await this.authorizationService.IsAuthorizedAnyForResource(
            this.HttpContext,
            todoList,
            Policies.MustBeOwnerOfTodoList))
        {
            return this.Forbid();
        }

        this.ViewData["returnUrlReferal"] = returnUrl;
        return await Task.FromResult(this.View("Delete", todoList.MapToTodoListModel()));
    }

    [HttpPost]
    [Authorize]
    [Route("Delete/{id:long}")]
    public async Task<IActionResult> DeleteRequest(long id, [FromForm] string returnUrl = "/")
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoListWebApiService.DeleteAsync(id);

        if (result.Failed)
        {
            if (result.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(result.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", result.ErrorDescription ?? string.Empty);
        }

        return this.Redirect(returnUrl);
    }

    [HttpGet]
    [Route("Details/{id:long}")]
    public async Task<IActionResult> Details(long id, string returnUrl = "/", [FromQuery] int page = 1)
    {
        if (!this.ModelState.IsValid)
        {
            return this.Redirect(returnUrl);
        }

        var result = await this.todoListWebApiService.GetByIdAsync(id);

        if (result.Failed)
        {
            return this.StatusCode(result.StatusCode);
        }

        var todoList = result.Value!;

        var tasksResult = await this.todoTaskWebApiService.GetAllTodoTasksOfTodoListByIdPaginatedAsync(id, page, this.pageSize);

        if (tasksResult.Failed)
        {
            if (tasksResult.StatusCode != StatusCodes.Status400BadRequest)
            {
                return this.StatusCode(tasksResult.StatusCode);
            }

            this.ModelState.AddModelError("Bad request.", tasksResult.ErrorDescription ?? string.Empty);
            return this.StatusCode(tasksResult.StatusCode);
        }

        var todoTaskPaginated = tasksResult.Value!;
        todoList.Tasks = todoTaskPaginated.Items;

        this.ViewData["returnUrlReferal"] = returnUrl;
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

    //[HttpGet]
    //[Route("TodoList/{todoListId:long}/Editors")]
    //[Authorize]
    //public async Task<IActionResult> Editors(long todoListId, string returnUrl = "/")
    //{
    //    if (!this.ModelState.IsValid)
    //    {
    //        return this.Redirect(returnUrl);
    //    }

    //    var result = await this.todoListWebApiService.GetByIdAsync(todoListId);

    //    if (result.Failed)
    //    {
    //        return this.StatusCode(result.StatusCode);
    //    }

    //    var todoList = result.Value!;

    //    if (!await this.authorizationService.IsAuthorizedAnyForResource(
    //        this.HttpContext,
    //        todoList,
    //        Policies.MustBeOwnerOfTodoList,
    //        Policies.MustBeEditorOfTodoList))
    //    {
    //        return this.Forbid();
    //    }


    //}
}
