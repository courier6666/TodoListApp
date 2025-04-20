using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Authorization.Constants;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.SharedFeatures.Factories;

namespace TodoListApp.WebApi.Controllers;

[Route("api/todotasks")]
[ApiController]
public class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly ITodoListDatabaseService todoListDatabaseService;

    private readonly IAuthorizationService authorizationService;

    private readonly ILogger<TodoTaskController> logger;

    public TodoTaskController(ITodoTaskDatabaseService todoTaskDatabaseService, ITodoListDatabaseService todoListDatabaseService, IAuthorizationService authorizationService, ILogger<TodoTaskController> logger)
    {
        this.logger = logger;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.todoListDatabaseService = todoListDatabaseService;
        this.authorizationService = authorizationService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> Add(TodoTaskModel todoTask)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            var foundTodoList = await this.todoListDatabaseService.GetByIdAsync(todoTask.TodoListId);
            if (foundTodoList == null)
            {
                return this.BadRequest(ApiResponse.ErrorResponse($"Todo list not found by id '{todoTask.TodoListId}'!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList,
                Policies.MustBeEditorOfTodoList))
            {
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to add task to todo list by id {foundTodoList.Id}!"));
            }

            todoTask.AssigneeId = this.HttpContext.User.GetId() ?? 0;
            await this.todoTaskDatabaseService.AddAsync(todoTask.MapToTodoTask());
            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message, ex);
            this.ModelState.AddModelError("Status not found!", "$Status not found by id '{todoTask.StatusId}'!");
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.ErrorResponse("An error occured while adding a new todo task!"));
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
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to delete task by id {id}!"));
            }

            bool result = this.todoTaskDatabaseService.DeleteById(id);
            await this.todoTaskDatabaseService.SaveAsync();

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
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while deleting a todo task!"));
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskModel todoTask)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            ArgumentNullException.ThrowIfNull(todoTask);

            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            // checking if todo list id of task is changed, in that case only admin is allowed to carry out such operation
            if (foundTodoTask.TodoListId != todoTask.TodoListId && !await this.authorizationService.IsAuthorizedAnyForResource(this.HttpContext, foundTodoTask))
            {
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"Only admin can change todo list id of todo task!"));
            }

            // checking general permission for editor, owner and admin
            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task by id {id}!"));
            }

            TodoTask todoTaskToUpdate = todoTask.MapToTodoTask();
            todoTaskToUpdate.Id = id;

            bool result = this.todoTaskDatabaseService.Update(todoTaskToUpdate);

            await this.todoTaskDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.NoContent();
            }

            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while updating a todo task!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskModel>> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        var foundTodoTask = await this.todoTaskDatabaseService.GetByIdAsync(id);

        if (foundTodoTask == null)
        {
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTask.MapToTodoTaskModel()));
    }

    [HttpGet("{id:long}/with-todolist")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskModel>> GetByIdWithTodoList(int id)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

        if (foundTodoTask == null)
        {
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTask.MapToTodoTaskModel()));
    }

    [HttpPatch("{id:long}/status/{statusId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> ChangeTaskStatusById(long id, long statusId)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task by id {id}!"));
            }

            var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, statusId);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo task status by id '{statusId}' not found."));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occured while changing task '{id}' status id to '{statusId}'!"));
        }
    }

    [HttpPatch("{id:long}/status")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> ChangeTaskStatus(long id, [FromBody] TodoTaskStatusModel todoTaskStatusModel)
    {
        if (todoTaskStatusModel == null)
        {
            this.ModelState.AddModelError("Todo task status is null.", "Todo task status is null!");
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task by id {id}!"));
            }

            var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, todoTaskStatusModel.Status);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo task status by name '{todoTaskStatusModel.Status}' not found."));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occured while changing task '{id}' status to '{todoTaskStatusModel.Status}'!"));
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength, [FromQuery] string? title = null)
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
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTasks = (title == null) ?
                    await this.todoTaskDatabaseService.GetAtPageAsync(page.Value, pageLength.Value) :
                    await this.todoTaskDatabaseService.GetAllTodoTasksByTitlePaginatedAsync(title, page.Value, pageLength.Value);

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel())));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTasks = (title == null) ?
                await this.todoTaskDatabaseService.GetAllAsync() :
                await this.todoTaskDatabaseService.GetAllTodoTasksByTitleAsync(title);

            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }
    }

    [HttpPatch("assigned/{taskId:long}/status")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> ChangeAssignedTaskStatus(long taskId, [FromBody] TodoTaskStatusModel todoTaskStatusModel)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        long assigneeId = this.HttpContext.User.GetId() ?? 0;

        try
        {
            ArgumentNullException.ThrowIfNull(todoTaskStatusModel);

            var result =
                await this.todoTaskDatabaseService.ChangeAssignedTaskStatusAsync(
                    assigneeId,
                    taskId,
                    todoTaskStatusModel.Status);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo task by id '{taskId}' of assignee by id '{assigneeId}' could not be found!"));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo task status by name '{todoTaskStatusModel.Status}' could not be found!"));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occured while changing assignee's '{assigneeId}' task '{taskId}' status to '{todoTaskStatusModel.Status}'!"));
        }
    }

    [HttpPatch("assigned/{taskId:long}/status/{statusId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> ChangeAssignedTaskStatus(long taskId, long statusId)
    {
        if (!this.ModelState.IsValid)
        {
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        long assigneeId = this.HttpContext.User.GetId() ?? 0;

        try
        {
            var result =
                await this.todoTaskDatabaseService.ChangeAssignedTaskStatusAsync(assigneeId, taskId, statusId);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo task by id '{taskId}' of assignee by id '{assigneeId}' could not be found!"));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo task status by id '{statusId}' could not be found!"));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occured while changing assignee's '{assigneeId}' task '{taskId}' status id to '{statusId}'!"));
        }
    }

    [HttpGet("assigned/{assigneeId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleAssignedTasksWithFilter(long assigneeId, [FromQuery, Bind(Prefix = "")] TodoTaskFilter? todoTaskFilter, [FromQuery] int? page, [FromQuery] int? pageLength)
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
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTasks = await this.todoTaskDatabaseService.GetAllFilteredAssignedTasksPaginatedAsync(assigneeId, todoTaskFilter, page.Value, pageLength.Value);

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel())));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoTasks = await this.todoTaskDatabaseService.GetAllFilteredAssignedTasksAsync(assigneeId, todoTaskFilter);

                return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");

            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }
    }

    [HttpGet("/api/todolists/{id:long}/todotasks")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTasksOfTodoListById(int id, [FromQuery] int? page, [FromQuery] int? pageLength)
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
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTasksForTodoList = await this.todoTaskDatabaseService.GetAllTasksForTodoListPaginatedAsync(id, page.Value, pageLength.Value);

                if (pagedTodoTasksForTodoList == null)
                {
                    return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
                }

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTasksForTodoList.MapTo(t => t.MapToTodoTaskModel())));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoTasksForTodoList = await this.todoTaskDatabaseService.GetAllTasksForTodoListAsync(id);

                if (todoTasksForTodoList == null)
                {
                    return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
                }

                return this.Ok(ApiResponseFactory.SuccessResponse(todoTasksForTodoList.Select(t => t.MapToTodoTaskModel())));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = new
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = this.ModelState
                    .Where(ms => ms.Value!.Errors.Any())
                    .ToDictionary(
                        ms => ms.Key,
                        ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
            };

            return this.BadRequest(errorDetails);
        }
    }
}
