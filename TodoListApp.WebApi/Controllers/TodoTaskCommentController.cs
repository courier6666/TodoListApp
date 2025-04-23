using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Controller for managing TodoTaskComments.
/// </summary>
[Route("api/todotaskcomments")]
[ApiController]
public class TodoTaskCommentController : ControllerBase
{
    private readonly ILogger<TodoTaskCommentController> logger;

    private readonly ITodoTaskCommentDatabaseService todoTaskCommentDatabaseService;

    private readonly IAuthorizationService authorizationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskCommentController"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="todoTaskCommentDatabaseService">The service for accessing the TodoTaskComments in the database.</param>
    /// <param name="authorizationService">The service for authorization checks.</param>
    public TodoTaskCommentController(ILogger<TodoTaskCommentController> logger, ITodoTaskCommentDatabaseService todoTaskCommentDatabaseService, IAuthorizationService authorizationService)
    {
        this.logger = logger;
        this.todoTaskCommentDatabaseService = todoTaskCommentDatabaseService;
        this.authorizationService = authorizationService;
    }

    /// <summary>
    /// Adds a new comment to a specific TodoTaskComment.
    /// </summary>
    /// <param name="todoTaskComment">The TodoTaskComment model containing information about the comment to be added.</param>
    /// <returns>
    /// - 204 NoContent if the comment is successfully added.<br/>
    /// - 400 BadRequest if the input is null or the model state is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 404 NotFound if the related TodoTask does not exist.<br/>
    /// - 500 InternalServerError if a database error occurs.
    /// </returns>
    /// <remarks>
    /// Requires authorization. This endpoint logs information and errors related to the comment creation process.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> Add(TodoTaskCommentModel todoTaskComment)
    {
        this.logger.LogGeneralInfo("Entering Add method.");

        if (todoTaskComment == null)
        {
            this.logger.LogValidationFailed("Todo task comment is null.");
            this.ModelState.AddModelError("Todo task comment.", "Todo task comment is null!");
            return this.BadRequest(this.CreateValidationErrorResponse());
        }

        if (!this.ModelState.IsValid)
        {
            var errorDetails = this.CreateValidationErrorResponse();
            this.logger.LogValidationFailed(string.Join(", ", this.GetModelStateErrors()));
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Adding a new todo list for user ID {todoTaskComment.AuthorId}.");

            await this.todoTaskCommentDatabaseService.AddAsync(todoTaskComment.MapToTodoTaskComment());
            await this.todoTaskCommentDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);

            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred($"Task not found by id '{todoTaskComment.TaskId}'.", ex);
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Task not found by id '{todoTaskComment.TaskId}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while adding a new todo task comment.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while adding a new todo task comment!"));
        }
    }

    /// <summary>
    /// Deletes a specific TodoTaskComment by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskComment to be deleted.</param>
    /// <returns>
    /// - 204 NoContent if the comment is successfully deleted.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to delete the comment.<br/>
    /// - 404 NotFound if the comment does not exist.<br/>
    /// - 500 InternalServerError if a database error occurs.
    /// </returns>
    /// <remarks>
    /// Requires authorization. This endpoint logs information and errors related to the deletion process.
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
        this.logger.LogGeneralInfo($"Entering Delete method for TodoTaskComment ID {id}.");
        if (!this.ModelState.IsValid)
        {
            var errorDetails = this.CreateValidationErrorResponse();
            this.logger.LogValidationFailed(string.Join(", ", this.GetModelStateErrors()));
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoTaskComment with ID {id}.");
            var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdWithTodoTaskAndTodoListAsync(id);

            if (foundTodoTaskComment == null)
            {
                this.logger.LogValidationFailed($"Todo task comment not found by ID {id}.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTaskComment,
                Policies.MustBeOwnerOfTodoTaskComment))
            {
                this.logger.LogValidationFailed($"User is not authorized to delete TodoTaskComment with ID {id}.");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"Todo task comment by id {id} is not allowed to be deleted by user with id {this.User.GetId() ?? 0}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to delete TodoTaskComment with ID {id}.");
            bool result = this.todoTaskCommentDatabaseService.DeleteById(id);
            await this.todoTaskCommentDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"Todo task comment not found during deletion with ID {id}.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while deleting TodoTaskComment with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while deleting a task comment!"));
        }
    }

    /// <summary>
    /// Updates an existing TodoTaskComment by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskComment to update.</param>
    /// <param name="todoTaskComment">The updated TodoTaskComment model.</param>
    /// <returns>
    /// - 204 NoContent if the comment is successfully updated.<br/>
    /// - 400 BadRequest if the input is invalid or contains mismatched IDs.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to update the comment.<br/>
    /// - 404 NotFound if the comment does not exist.<br/>
    /// - 500 InternalServerError if a database error occurs.
    /// </returns>
    /// <remarks>
    /// Requires authorization. This endpoint logs information and errors related to the update process.
    /// </remarks>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskCommentModel todoTaskComment)
    {
        this.logger.LogGeneralInfo($"Entering Update method for TodoTaskComment ID {id}.");
        if (!this.ModelState.IsValid)
        {
            var errorDetails = this.CreateValidationErrorResponse();
            this.logger.LogValidationFailed(string.Join(", ", this.GetModelStateErrors()));
            return this.BadRequest(errorDetails);
        }

        try
        {
            ValidateTodoTaskCommentModelNotNull(todoTaskComment);

            this.logger.LogGeneralInfo($"Attempting to retrieve TodoTaskComment with ID {id}.");
            var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdWithTodoTaskAndTodoListAsync(id);

            if (foundTodoTaskComment == null)
            {
                this.logger.LogValidationFailed($"Todo task comment not found by ID {id}.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
            }

            if (foundTodoTaskComment.TaskId != todoTaskComment.TaskId)
            {
                this.logger.LogValidationFailed("Task ID mismatch.");
                this.ModelState.AddModelError("Task id mismatch.", "Todo task comment's task id must not be modified! Provide comment's original task id!");
                var errorDetails = this.CreateValidationErrorResponse();
                return this.BadRequest(errorDetails);
            }

            if (foundTodoTaskComment.AuthorId != todoTaskComment.AuthorId)
            {
                this.logger.LogValidationFailed("Author ID mismatch.");
                this.ModelState.AddModelError("Author id mismatch.", "Todo task comment's author id must not be modified! Provide comment's original author id!");
                var errorDetails = this.CreateValidationErrorResponse();
                return this.BadRequest(errorDetails);
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTaskComment,
                Policies.MustBeOwnerOfTodoTaskComment))
            {
                this.logger.LogValidationFailed($"User is not authorized to update TodoTaskComment with ID {id}.");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"Todo task comment by id {id} is not allowed to be updated by user with id {this.User.GetId() ?? 0}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to update TodoTaskComment with ID {id}.");
            TodoTaskComment todoTaskCommentToUpdate = todoTaskComment.MapToTodoTaskComment();
            todoTaskCommentToUpdate.Id = id;

            bool result = this.todoTaskCommentDatabaseService.Update(todoTaskCommentToUpdate);
            await this.todoTaskCommentDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"Todo task comment not found during update with ID {id}.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while updating TodoTaskComment with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while updating a task comment!"));
        }
    }

    /// <summary>
    /// Retrieves a specific TodoTaskComment by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskComment to retrieve.</param>
    /// <returns>
    /// - 200 OK with the requested comment if found.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the comment does not exist.
    /// </returns>
    /// <remarks>
    /// This endpoint logs information and errors related to the retrieval process.
    /// </remarks>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskCommentModel>> GetById(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetById method for TodoTaskComment ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve TodoTaskComment with ID {id}.");
        var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdAsync(id);

        if (foundTodoTaskComment == null)
        {
            this.logger.LogValidationFailed($"Todo task comment not found by ID {id}.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskComment.MapToTodoTaskCommentModel()));
    }

    /// <summary>
    /// Retrieves a specific TodoTaskComment by its ID, including its related TodoTask and TodoList.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskComment to retrieve.</param>
    /// <returns>
    /// - 200 OK with the comment and related task and list if found.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the comment does not exist.
    /// </returns>
    /// <remarks>
    /// Requires authorization. This endpoint logs information and errors related to the retrieval process.
    /// </remarks>
    [HttpGet("{id:long}/with-task-and-todolist")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskCommentModel>> GetByIdWithTodoTaskAndTodoList(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetByIdWithTodoTaskAndTodoList method for TodoTaskComment ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve TodoTaskComment with ID {id} including its task and todo list.");
        var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdWithTodoTaskAndTodoListAsync(id);

        if (foundTodoTaskComment == null)
        {
            this.logger.LogValidationFailed($"Todo task comment not found by ID {id}.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskComment.MapToTodoTaskCommentModel()));
    }

    /// <summary>
    /// Retrieves multiple TodoTaskComments. Supports optional pagination.
    /// </summary>
    /// <param name="page">The page number for paginated results (optional).</param>
    /// <param name="pageLength">The number of items per page (optional).</param>
    /// <returns>
    /// - 200 OK with all comments or the paginated result.<br/>
    /// - 400 BadRequest if pagination parameters are invalid or incomplete.
    /// </returns>
    /// <remarks>
    /// This endpoint logs information and errors related to the comment list retrieval process.
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo("Entering GetMultiple method.");

        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Either both page and pageLength must be provided or neither.");
            this.ModelState.AddModelError("Not full page details.", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number incorrect.", "Page number is less than or equal zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length incorrect.", "Page length is less than or equal zero!");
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
            if (page != null && pageLength != null)
            {
                this.logger.LogGeneralInfo($"Fetching paginated TodoTaskComments for page {page} with page length {pageLength}.");
                var pagedTodoTaskComments = await this.todoTaskCommentDatabaseService.GetAtPageAsync(page.Value, pageLength.Value);

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskCommentModel())));
            }

            this.logger.LogGeneralInfo("Fetching all TodoTaskComments.");
            var todoTaskComments = await this.todoTaskCommentDatabaseService.GetAllAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTaskComments.Select(c => c.MapToTodoTaskCommentModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while fetching TodoTaskComments due to invalid page details.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }

    /// <summary>
    /// Retrieves all TodoTaskComments associated with a specific TodoTask. Supports optional pagination.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask.</param>
    /// <param name="page">The page number for paginated results (optional).</param>
    /// <param name="pageLength">The number of items per page (optional).</param>
    /// <returns>
    /// - 200 OK with all or paginated comments if the task exists.<br/>
    /// - 400 BadRequest if pagination parameters are invalid or incomplete.<br/>
    /// - 404 NotFound if the task does not exist.
    /// </returns>
    /// <remarks>
    /// Requires authorization. This endpoint logs information and errors related to the comment retrieval process for the task.
    /// </remarks>
    [HttpGet("/api/todotasks/{taskId:long}/comments")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMultipleCommentsOfTask(long taskId, [FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetMultipleCommentsOfTask method for Task ID {taskId}.");

        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Either both page and pageLength must be provided or neither.");
            this.ModelState.AddModelError("Not full page details.", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number incorrect.", "Page number is less than or equal zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length incorrect.", "Page length is less than or equal zero!");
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
            if (page != null && pageLength != null)
            {
                this.logger.LogGeneralInfo($"Fetching paginated comments for Task ID {taskId}, page {page}, and page length {pageLength}.");
                var pagedTodoTaskComments = await this.todoTaskCommentDatabaseService.GetAllCommentsForTaskPaginatedAsync(taskId, page.Value, pageLength.Value);

                if (pagedTodoTaskComments == null)
                {
                    this.logger.LogValidationFailed($"Task not found by ID {taskId}.");
                    return this.NotFound($"Task not found by id '{taskId}'.");
                }

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskCommentModel())));
            }

            this.logger.LogGeneralInfo($"Fetching all comments for Task ID {taskId}.");
            var todoTaskComments = await this.todoTaskCommentDatabaseService.GetAllCommentsForTaskAsync(taskId);

            if (todoTaskComments == null)
            {
                this.logger.LogValidationFailed($"Task not found by ID {taskId}.");
                return this.NotFound($"Task not found by id '{taskId}'.");
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTaskComments.Select(c => c.MapToTodoTaskCommentModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while fetching comments for Task ID {taskId} due to invalid page details.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }

    private static void ValidateTodoTaskCommentModelNotNull(TodoTaskCommentModel todoTaskComment)
    {
        ArgumentNullException.ThrowIfNull(todoTaskComment);
    }
}
