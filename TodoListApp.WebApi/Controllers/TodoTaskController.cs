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

/// <summary>
/// Controller responsible for handling operations related to TodoTasks.
/// </summary>
/// <remarks>
/// This controller includes endpoints to manage TodoTask entities, such as retrieving, creating, and updating tasks.
/// </remarks>
[Route("api/todotasks")]
[ApiController]
public class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly ITodoListDatabaseService todoListDatabaseService;

    private readonly IAuthorizationService authorizationService;

    private readonly ILogger<TodoTaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    /// <param name="todoTaskDatabaseService">The service used to interact with TodoTasks in the database.</param>
    /// <param name="todoListDatabaseService">The service used to interact with TodoLists in the database.</param>
    /// <param name="authorizationService">The service used to authorize user actions.</param>
    /// <param name="logger">The logger used for logging information and errors.</param>
    public TodoTaskController(ITodoTaskDatabaseService todoTaskDatabaseService, ITodoListDatabaseService todoListDatabaseService, IAuthorizationService authorizationService, ILogger<TodoTaskController> logger)
    {
        this.logger = logger;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.todoListDatabaseService = todoListDatabaseService;
        this.authorizationService = authorizationService;
    }

    /// <summary>
    /// Adds a new TodoTask to the specified TodoList.
    /// </summary>
    /// <param name="todoTask">The TodoTask to add.</param>
    /// <returns>
    /// - 204 NoContent if the TodoTask is successfully added.<br/>
    /// - 400 BadRequest if the TodoTask is null or invalid.<br/>
    /// - 401 Unauthorized if the user is not authorized.<br/>
    /// - 403 Forbidden if the user is not allowed to add tasks to the specified TodoList.<br/>
    /// - 500 InternalServerError if an error occurs while adding the TodoTask.
    /// </returns>
    /// <remarks>
    /// This endpoint logs information and errors related to adding a new TodoTask.
    /// Requires authorization for the user to add tasks to the TodoList.
    /// </remarks>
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

    /// <summary>
    /// Deletes an existing TodoTask.
    /// </summary>
    /// <param name="id">The ID of the TodoTask to delete.</param>
    /// <returns>
    /// - 204 NoContent if the TodoTask is successfully deleted.<br/>
    /// - 400 BadRequest if the request is invalid.<br/>
    /// - 404 NotFound if the TodoTask with the specified ID is not found.<br/>
    /// - 401 Unauthorized if the user is not authorized.<br/>
    /// - 403 Forbidden if the user is not allowed to delete the TodoTask.
    /// </returns>
    /// <remarks>
    /// This endpoint logs information and errors related to deleting a TodoTask.
    /// Requires authorization for the user to delete the TodoTask.
    /// </remarks>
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

    /// <summary>
    /// Updates an existing TodoTask.
    /// </summary>
    /// <param name="id">The ID of the TodoTask to update.</param>
    /// <param name="todoTask">The updated TodoTask data.</param>
    /// <returns>
    /// - 204 NoContent if the TodoTask is successfully updated.<br/>
    /// - 400 BadRequest if the request is invalid.<br/>
    /// - 404 NotFound if the TodoTask with the specified ID is not found.<br/>
    /// - 401 Unauthorized if the user is not authorized.<br/>
    /// - 403 Forbidden if the user is not allowed to update the TodoTask.
    /// </returns>
    /// <remarks>
    /// This endpoint logs information and errors related to updating a TodoTask.
    /// Requires authorization for the user to update the TodoTask.
    /// </remarks>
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
            ValidateTodoTaskModelNotNull(todoTask);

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

    /// <summary>
    /// Retrieves a TodoTask by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTask to retrieve.</param>
    /// <returns>
    /// - 200 OK with the TodoTask data if the TodoTask exists.<br/>
    /// - 400 BadRequest if the request is invalid.<br/>
    /// - 404 NotFound if the TodoTask with the specified ID is not found.
    /// </returns>
    /// <remarks>
    /// This endpoint logs information and errors related to retrieving a TodoTask.
    /// </remarks>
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

    /// <summary>
    /// Retrieves a TodoTask by its ID, including its associated TodoList.
    /// </summary>
    /// <param name="id">The ID of the TodoTask.</param>
    /// <returns>
    /// - 200 OK if the TodoTask with the associated TodoList is found.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the TodoTask is not found by the given ID.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint logs general information about the retrieval process. It returns the TodoTask along with its associated TodoList if found.
    /// </remarks>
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

    /// <summary>
    /// Changes the status of a TodoTask by its ID and the specified status ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTask.</param>
    /// <param name="statusId">The ID of the new status for the TodoTask.</param>
    /// <returns>
    /// - 200 OK if the status is successfully updated.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to update the TodoTask status.<br/>
    /// - 404 NotFound if the TodoTask or the status is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint logs the status change process and requires authorization for the user to update the status of the TodoTask.
    /// </remarks>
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

    /// <summary>
    /// Changes the status of a TodoTask by its ID and the specified status in the request body.
    /// </summary>
    /// <param name="id">The ID of the TodoTask.</param>
    /// <param name="todoTaskStatusModel">The model containing the status to change to.</param>
    /// <returns>
    /// - 200 OK if the status is successfully updated.<br/>
    /// - 400 BadRequest if the model state is invalid or the status model is null.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to update the TodoTask status.<br/>
    /// - 404 NotFound if the TodoTask or the status is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint logs the status change process and requires authorization for the user to update the status of the TodoTask.
    /// </remarks>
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

    /// <summary>
    /// Retrieves a paginated list of TodoTasks based on the specified query parameters.
    /// </summary>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of items per page for pagination.</param>
    /// <param name="title">The optional filter to retrieve TodoTasks by title.</param>
    /// <returns>
    /// - 200 OK if the TodoTasks are successfully retrieved.<br/>
    /// - 400 BadRequest if pagination parameters are invalid.<br/>
    /// - 404 NotFound if no TodoTasks are found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint fetches TodoTasks with optional pagination and title filtering. It requires valid pagination details and
    /// logs the validation and request handling processes.
    /// </remarks>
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

    /// <summary>
    /// Changes the status of a TodoTask assigned to the current user by its ID and the specified status in the request body.
    /// </summary>
    /// <param name="taskId">The ID of the assigned TodoTask.</param>
    /// <param name="todoTaskStatusModel">The model containing the status to change to.</param>
    /// <returns>
    /// - 200 OK if the status is successfully updated.<br/>
    /// - 400 BadRequest if the model state is invalid or the status model is null.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to update the TodoTask status.<br/>
    /// - 404 NotFound if the TodoTask or status is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint allows a user to change the status of a TodoTask assigned to them. The task and status must exist, and
    /// the user must be authenticated and authorized to perform this action.
    /// </remarks>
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

    /// <summary>
    /// Changes the status of a TodoTask assigned to the current user by its ID and the specified status ID in the URL.
    /// </summary>
    /// <param name="taskId">The ID of the assigned TodoTask.</param>
    /// <param name="statusId">The ID of the status to change the task to.</param>
    /// <returns>
    /// - 200 OK if the status is successfully updated.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to update the TodoTask status.<br/>
    /// - 404 NotFound if the TodoTask or status is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint allows a user to change the status of a TodoTask assigned to them using a status ID. The task and status.
    /// must exist, and the user must be authenticated and authorized to perform this action.
    /// </remarks>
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

    /// <summary>
    /// Retrieves multiple TodoTasks assigned to a specific assignee, with optional filtering and pagination.
    /// </summary>
    /// <param name="assigneeId">The ID of the assignee for whom the tasks are being fetched.</param>
    /// <param name="todoTaskFilter">Optional filter model to filter the TodoTasks based on certain criteria.</param>
    /// <param name="page">The page number for pagination (optional).</param>
    /// <param name="pageLength">The number of tasks per page (optional).</param>
    /// <returns>
    /// - 200 OK if tasks are successfully retrieved with or without pagination.<br/>
    /// - 400 BadRequest if pagination parameters are invalid or incomplete.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 404 NotFound if no tasks are found for the provided assignee.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint allows the retrieval of tasks assigned to a specific assignee, optionally filtered and paginated.
    /// It logs all interactions, including validation failures and request handling status.
    /// </remarks>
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

    /// <summary>
    /// Retrieves the tasks of a specific TodoList, with optional pagination.
    /// </summary>
    /// <param name="id">The ID of the TodoList.</param>
    /// <param name="page">The page number for pagination (optional).</param>
    /// <param name="pageLength">The number of tasks per page (optional).</param>
    /// <returns>
    /// - 200 OK if tasks are successfully retrieved from the TodoList.<br/>
    /// - 400 BadRequest if pagination parameters are invalid or incomplete.<br/>
    /// - 404 NotFound if the TodoList with the specified ID is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint retrieves tasks from a TodoList by its ID, optionally supporting pagination.
    /// It includes error handling and logs for both validation and request statuses.
    /// </remarks>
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

    private static void ValidateTodoTaskModelNotNull(TodoTaskModel todoTask)
    {
        ArgumentNullException.ThrowIfNull(todoTask);
    }
}
