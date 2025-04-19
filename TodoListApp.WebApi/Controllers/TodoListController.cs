using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Services.Interfaces.Exceptions;
using Microsoft.AspNetCore.Components.Forms;

namespace TodoListApp.WebApi.Controllers;
[Route("api/todolists")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListService;

    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly IAuthorizationService authorizationService;

    private readonly ILogger<TodoListController> logger;

    public TodoListController(ITodoListDatabaseService todoListService,
        ITodoTaskDatabaseService todoTaskDatabaseService,
        IAuthorizationService authorizationService,
        ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.authorizationService = authorizationService;
        this.logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> Add(TodoListModel todoList)
    {
        if (todoList == null)
        {
            return this.BadRequest("Provided todo list model is null!");
        }

        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            todoList.AuthorId = this.HttpContext.User.GetId() ?? 0;
            await this.todoListService.AddAsync(todoList.MapToTodoList());

            await this.todoListService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while adding a new todo list!");
        }
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                return this.NotFound(id);
            }

            if (!await this.authorizationService.
                IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList))
            {
                return this.Forbid();
            }

            bool result = this.todoListService.DeleteById(id);
            await this.todoListService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.NoContent();
            }

            return this.NotFound();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while deleting a todo list!");
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] TodoListModel todolist)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                return this.NotFound($"Todo list not found by id '{id}'.");
            }

            var todoList = todolist.MapToTodoList();
            todolist.Id = id;

            if (todoList.AuthorId != foundTodoList.AuthorId && !(await this.authorizationService.AuthorizeAsync(this.HttpContext.User, Policies.MustBeAdmin)).Succeeded)
            {
                return this.Forbid();
            }

            if (!await this.authorizationService.
                IsAuthorizedAnyForResource(
                this.HttpContext,
                todoList,
                Policies.MustBeOwnerOfTodoList,
                Policies.MustBeEditorOfTodoList))
            {
                return this.Forbid();
            }

            bool result = this.todoListService.Update(todoList);

            await this.todoListService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.NoContent();
            }

            return this.NotFound($"Todo list not found by id '{id}'.");
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex, "An error occured while updating a todo list!");
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while updating a todo list!");
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength)
    {
        if (page == null ^ pageLength == null)
        {
            this.ModelState.AddModelError("Not full page details.", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.ModelState.AddModelError("Page number incorrect.", "Page number is less than or equal zero!");
        }

        if (pageLength <= 0)
        {
            this.ModelState.AddModelError("Page length incorrect.", "Page length is less than or equal zero!");
        }

        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoLists = await this.todoListService.GetAtPageAsync(page.Value, pageLength.Value);

                return this.Ok(pagedTodoLists.MapTo(t => t.MapToTodoListModel()));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoLists = await this.todoListService.GetAllAsync();

                return this.Ok(todoLists.Select(t => t.MapToTodoListModel()));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(StatusCodes.Status400BadRequest, "Provided invalid page details!");
        }
    }

    [HttpGet("of-user/{userId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleOfUser(long userId, [FromQuery] int? page, [FromQuery] int? pageLength)
    {
        if (page == null ^ pageLength == null)
        {
            this.ModelState.AddModelError("Not full page details.", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.ModelState.AddModelError("Page number incorrect.", "Page number is less than or equal zero!");
        }

        if (pageLength <= 0)
        {
            this.ModelState.AddModelError("Page length incorrect.", "Page length is less than or equal zero!");
        }

        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoLists = await this.todoListService.GetAllOfUserByIdPaginatedAsync(userId, page.Value, pageLength.Value);

                return this.Ok(pagedTodoLists.MapTo(t => t.MapToTodoListModel()));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoLists = await this.todoListService.GetAllOfUserByIdAsync(userId);

                return this.Ok(todoLists.Select(t => t.MapToTodoListModel()));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(StatusCodes.Status400BadRequest, "Provided invalid page details!");
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListModel>> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var foundTodoList = await this.todoListService.GetByIdAsync(id);

        if (foundTodoList == null)
        {
            return this.NotFound($"Todo list by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoList.MapToTodoListModel());
    }

    [HttpGet("{id:long}/with-tasks")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListModel>> GetWithTasksById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var foundTodoList = await this.todoListService.GetByIdIncludingTasksAsync(id);

        if (foundTodoList == null)
        {
            return this.NotFound($"Todo list by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoList.MapToTodoListModel());
    }

    [HttpPost("{id:long}/editors/{editorId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> AddEditorToTodoListAsync(long id, long editorId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                return this.NotFound($"Todo list by id '{id}' not found.");
            }

            if (!await this.authorizationService.
                IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList))
            {
                return this.Forbid();
            }

            await this.todoListService.AddEditorToTodoListAsync(id, editorId);
            await this.todoListService.SaveAsync();

            return this.NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex, "An error occured while adding editor to todo list!");
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while adding editor to todo list!");
        }
    }

    [HttpDelete("{id:long}/editors/{editorId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> RemoveEditorFromTodoListAsync(long id, long editorId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                return this.NotFound($"Todo list by id '{id}' not found.");
            }

            if (!await this.authorizationService.
                IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList))
            {
                return this.Forbid();
            }

            await this.todoListService.RemoveEditorFromTodoListAsync(id, editorId);
            await this.todoListService.SaveAsync();

            return this.NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex, "An error occured while removing editor from todo list!");
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while removing editor from todo list!");
        }
    }

    [HttpGet("{id:long}/editors/is-editor")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> IsAllowedToEditListByUser(long id, [FromQuery] long userId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var result = await this.todoListService.IsAllowedToEditListByUserAsync(id, userId);
            return this.Ok(result);
        }
        catch (EntityNotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex, "An error occured while checking editor access for user!");
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while checking editor access for user!");
        }
    }

    [HttpGet("{id:long}/editors/are-editors")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> AreAllowedToEditListByUsers(long id, [FromQuery] long[] userIds)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var result = await this.todoListService.AreAllowedToEditListByUsersAsync(id, userIds);
            return this.Ok(result);
        }
        catch (EntityNotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex, "An error occured while checking editor access for user!");
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while checking editor access for user!");
        }
    }

    [HttpGet("{id:long}/editors")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> GetEditorsOfTodoListById(long id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            var result = await this.todoListService.GetEditorsOfTodoListByIdAsync(id);
            return this.Ok(result);
        }
        catch (EntityNotFoundException ex)
        {
            return this.NotFound(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex, "An error occured while getting editors of todo list!");
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while checking editor access for user!");
        }
    }
}
