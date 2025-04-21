using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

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
        this.logger.LogGeneralInfo("Entering Add method.");

        if (todoTask == null)
        {
            this.logger.LogValidationFailed("Todo task is null.");
            this.ModelState.AddModelError("Todo task is null.", "Todo task is null!");
            return this.BadRequest(this.CreateValidationErrorResponse());
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to add a new TodoTask to TodoList ID {todoTask.TodoListId}.");
            var foundTodoList = await this.todoListDatabaseService.GetByIdAsync(todoTask.TodoListId);

            if (foundTodoList == null)
            {
                this.logger.LogValidationFailed($"TodoList not found by ID {todoTask.TodoListId}.");
                return this.BadRequest(ApiResponse.ErrorResponse($"Todo list not found by id '{todoTask.TodoListId}'!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList,
                Policies.MustBeEditorOfTodoList))
            {
                this.logger.LogValidationFailed($"User is not authorized to add tasks to TodoList ID {foundTodoList.Id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to add task to todo list by id {foundTodoList.Id}!"));
            }

            todoTask.AssigneeId = this.HttpContext.User.GetId() ?? 0;
            await this.todoTaskDatabaseService.AddAsync(todoTask.MapToTodoTask());
            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while adding a new TodoTask to TodoList ID {todoTask.TodoListId}.", ex);
            this.ModelState.AddModelError("Status not found!", $"Status not found by id '{todoTask.StatusId}'!");
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while adding a new TodoTask.", ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.ErrorResponse("An error occurred while adding a new todo task!"));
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
        this.logger.LogGeneralInfo($"Entering Delete method for TodoTask ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoTask with ID {id}.");
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"TodoTask not found by ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                this.logger.LogValidationFailed($"User is not authorized to delete TodoTask ID {id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to delete task by id {id}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to delete TodoTask with ID {id}.");
            bool result = this.todoTaskDatabaseService.DeleteById(id);
            await this.todoTaskDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"TodoTask not found during deletion with ID {id}.");
            return this.NotFound();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while deleting TodoTask with ID {id}.", ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.ErrorResponse("An error occurred while deleting a todo task!"));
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
        this.logger.LogGeneralInfo($"Entering Update method for TodoTask ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            ArgumentNullException.ThrowIfNull(todoTask);

            this.logger.LogGeneralInfo($"Attempting to retrieve TodoTask with ID {id}.");
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"TodoTask not found by ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            // checking if list id of task is changed, in that case only admin is allowed to carry out such operation
            if (foundTodoTask.TodoListId != todoTask.TodoListId)
            {
                this.logger.LogValidationFailed($"TodoList ID mismatch for TodoTask ID {id}. Only admin can change the TodoList ID.");
                if (!await this.authorizationService.IsAuthorizedAnyForResource(this.HttpContext, foundTodoTask))
                {
                    return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"Only admin can change todo list id of todo task!"));
                }
            }

            // checking general permission for editor, owner and admin
            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                this.logger.LogValidationFailed($"User is not authorized to update TodoTask ID {id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task by id {id}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to update TodoTask with ID {id}.");
            TodoTask todoTaskToUpdate = todoTask.MapToTodoTask();
            todoTaskToUpdate.Id = id;

            bool result = this.todoTaskDatabaseService.Update(todoTaskToUpdate);
            await this.todoTaskDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"TodoTask not found during update with ID {id}.");
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while updating TodoTask with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while updating a todo task!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskModel>> GetById(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetById method for TodoTask ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve TodoTask with ID {id}.");
        var foundTodoTask = await this.todoTaskDatabaseService.GetByIdAsync(id);

        if (foundTodoTask == null)
        {
            this.logger.LogValidationFailed($"TodoTask not found by ID {id}.");
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTask.MapToTodoTaskModel()));
    }

    [HttpGet("{id:long}/with-todolist")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskModel>> GetByIdWithTodoList(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetByIdWithTodoList method for TodoTask ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve TodoTask with ID {id} including its associated TodoList.");
        var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

        if (foundTodoTask == null)
        {
            this.logger.LogValidationFailed($"TodoTask not found by ID {id}.");
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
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
        this.logger.LogGeneralInfo($"Entering ChangeTaskStatusById method for TodoTask ID {id} with Status ID {statusId}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoTask with ID {id}.");
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"TodoTask not found by ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                this.logger.LogValidationFailed($"User is not authorized to change the status of TodoTask ID {id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task by id {id}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to change the status of TodoTask ID {id} to Status ID {statusId}.");
            var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, statusId);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"TodoTask not found by ID {id} during status change.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                this.logger.LogValidationFailed($"Status not found by ID {statusId} during status change for TodoTask ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo task status by id '{statusId}' not found."));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while changing the status of TodoTask ID {id} to Status ID {statusId}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occurred while changing task '{id}' status id to '{statusId}'!"));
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
        this.logger.LogGeneralInfo($"Entering ChangeTaskStatus method for TodoTask ID {id}.");

        if (todoTaskStatusModel == null)
        {
            this.logger.LogValidationFailed("Todo task status is null.");
            this.ModelState.AddModelError("Todo task status is null.", "Todo task status is null!");
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoTask with ID {id}.");
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(id);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"TodoTask not found by ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeOwnerOfTodoTask,
                Policies.MustBeEditorOfTodoTask))
            {
                this.logger.LogValidationFailed($"User is not authorized to change the status of TodoTask ID {id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task by id {id}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to change the status of TodoTask ID {id} to '{todoTaskStatusModel.Status}'.");
            var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, todoTaskStatusModel.Status);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"TodoTask not found by ID {id} during status change.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Task by id '{id}' not found."));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                this.logger.LogValidationFailed($"Status '{todoTaskStatusModel.Status}' not found during status change for TodoTask ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo task status by name '{todoTaskStatusModel.Status}' not found."));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while changing the status of TodoTask ID {id} to '{todoTaskStatusModel.Status}'.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occurred while changing task '{id}' status to '{todoTaskStatusModel.Status}'!"));
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength, [FromQuery] string? title = null)
    {
        this.logger.LogGeneralInfo("Entering GetMultiple method.");

        // Validate pagination parameters
        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Both page and pageLength must be provided together.");
            this.ModelState.AddModelError("Page details", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number", "Page number must be greater than zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length", "Page length must be greater than zero!");
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Fetching TodoTasks with title filter '{title}', page {page}, and pageLength {pageLength}.");

            if (page != null && pageLength != null)
            {
                var pagedTodoTasks = (title == null) ?
                    await this.todoTaskDatabaseService.GetAtPageAsync(page.Value, pageLength.Value) :
                    await this.todoTaskDatabaseService.GetAllTodoTasksByTitlePaginatedAsync(title, page.Value, pageLength.Value);

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel())));
            }

            var todoTasks = (title == null) ?
                await this.todoTaskDatabaseService.GetAllAsync() :
                await this.todoTaskDatabaseService.GetAllTodoTasksByTitleAsync(title);

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("Invalid page details provided.", ex);
            this.ModelState.AddModelError("Invalid page details", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }
    }

    [HttpPatch("assigned/{taskId:long}/status")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> ChangeAssignedTaskStatus(long taskId, [FromBody] TodoTaskStatusModel todoTaskStatusModel)
    {
        this.logger.LogGeneralInfo($"Entering ChangeAssignedTaskStatus method for Task ID {taskId}.");

        if (todoTaskStatusModel == null)
        {
            this.logger.LogValidationFailed("Todo task status is null.");
            this.ModelState.AddModelError("Todo task status is null.", "Todo task status is null!");
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        long assigneeId = this.HttpContext.User.GetId() ?? 0;

        try
        {
            this.logger.LogGeneralInfo($"Attempting to change the status of Task ID {taskId} for Assignee ID {assigneeId} to '{todoTaskStatusModel.Status}'.");

            var result = await this.todoTaskDatabaseService.ChangeAssignedTaskStatusAsync(
                assigneeId,
                taskId,
                todoTaskStatusModel.Status);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"Task by ID {taskId} for Assignee ID {assigneeId} not found.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id '{taskId}' for assignee by id '{assigneeId}' not found."));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                this.logger.LogValidationFailed($"Status '{todoTaskStatusModel.Status}' not found for Task ID {taskId}.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Status '{todoTaskStatusModel.Status}' not found."));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while changing the status of Task ID {taskId} for Assignee ID {assigneeId} to '{todoTaskStatusModel.Status}'.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occurred while changing the status of Task ID '{taskId}' to '{todoTaskStatusModel.Status}'."));
        }
    }

    [HttpPatch("assigned/{taskId:long}/status/{statusId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> ChangeAssignedTaskStatus(long taskId, long statusId)
    {
        this.logger.LogGeneralInfo($"Entering ChangeAssignedTaskStatus method for Task ID {taskId} with Status ID {statusId}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        long assigneeId = this.HttpContext.User.GetId() ?? 0;

        try
        {
            this.logger.LogGeneralInfo($"Attempting to change the status of Task ID {taskId} for Assignee ID {assigneeId} to Status ID {statusId}.");

            var result = await this.todoTaskDatabaseService.ChangeAssignedTaskStatusAsync(assigneeId, taskId, statusId);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"Task by ID {taskId} for Assignee ID {assigneeId} not found.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id '{taskId}' for assignee by id '{assigneeId}' not found."));
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                this.logger.LogValidationFailed($"Status ID {statusId} not found for Task ID {taskId}.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Status by id '{statusId}' not found."));
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while changing the status of Task ID {taskId} for Assignee ID {assigneeId} to Status ID {statusId}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse($"An error occurred while changing the status of Task ID '{taskId}' to Status ID '{statusId}'."));
        }
    }

    [HttpGet("assigned/{assigneeId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleAssignedTasksWithFilter(
        long assigneeId,
        [FromQuery, Bind(Prefix = "")] TodoTaskFilter? todoTaskFilter,
        [FromQuery] int? page,
        [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetMultipleAssignedTasksWithFilter method for Assignee ID {assigneeId}.");

        // Validate pagination parameters
        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Both page and pageLength must be provided together.");
            this.ModelState.AddModelError("Page details", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number", "Page number must be greater than zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length", "Page length must be greater than zero!");
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Fetching assigned tasks for Assignee ID {assigneeId} with filters and pagination.");

            if (page != null && pageLength != null)
            {
                var pagedTodoTasks = await this.todoTaskDatabaseService.GetAllFilteredAssignedTasksPaginatedAsync(
                    assigneeId,
                    todoTaskFilter,
                    page.Value,
                    pageLength.Value);

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel())));
            }

            var todoTasks = await this.todoTaskDatabaseService.GetAllFilteredAssignedTasksAsync(assigneeId, todoTaskFilter);

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("Invalid page details provided.", ex);
            this.ModelState.AddModelError("Invalid page details", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }
    }

    [HttpGet("/api/todolists/{id:long}/todotasks")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTasksOfTodoListById(int id, [FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetTasksOfTodoListById method for TodoList ID {id}.");

        // Validate pagination parameters
        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Both page and pageLength must be provided together.");
            this.ModelState.AddModelError("Page details", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number", "Page number must be greater than zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length", "Page length must be greater than zero!");
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Fetching tasks for TodoList ID {id} with pagination.");

            if (page != null && pageLength != null)
            {
                var pagedTodoTasks = await this.todoTaskDatabaseService.GetAllTasksForTodoListPaginatedAsync(id, page.Value, pageLength.Value);

                if (pagedTodoTasks == null)
                {
                    this.logger.LogValidationFailed($"TodoList by ID {id} not found.");
                    return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
                }

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel())));
            }

            var todoTasks = await this.todoTaskDatabaseService.GetAllTasksForTodoListAsync(id);

            if (todoTasks == null)
            {
                this.logger.LogValidationFailed($"TodoList by ID {id} not found.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("Invalid page details provided.", ex);
            this.ModelState.AddModelError("Invalid page details", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }
    }
}
