using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Controller responsible for handling searching TodoTasks by tags.
/// </summary>
[Route("api/todotasks")]
[ApiController]
public class TodoTaskSearchbyTagController : ControllerBase
{
    private readonly ILogger<TodoTaskSearchbyTagController> logger;

    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskSearchbyTagController"/> class.
    /// </summary>
    /// <param name="logger">The logger instance for logging information and errors in the controller.</param>
    /// <param name="todoTaskDatabaseService">The service responsible for interacting with the TodoTask database.</param>
    /// <remarks>
    /// This constructor injects the dependencies required for the controller to function:
    /// - Logger for logging operations
    /// - Service for accessing and managing TodoTask data in the database.
    /// </remarks>
    public TodoTaskSearchbyTagController(ILogger<TodoTaskSearchbyTagController> logger, ITodoTaskDatabaseService todoTaskDatabaseService)
    {
        this.logger = logger;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
    }

    /// <summary>
    /// Retrieves multiple TodoTasks associated with a specified tag ID, with optional pagination.
    /// </summary>
    /// <param name="tagId">The ID of the tag associated with the TodoTasks.</param>
    /// <param name="page">The page number for pagination (optional).</param>
    /// <param name="pageLength">The number of items per page for pagination (optional).</param>
    /// <returns>
    /// - 200 OK if the TodoTasks are successfully retrieved.<br/>
    /// - 400 BadRequest if the pagination parameters are invalid.<br/>
    /// - 404 NotFound if no TodoTasks are found for the given tag ID.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint supports pagination for fetching TodoTasks based on tag ID. If pagination parameters are provided, it will return a paginated result.
    /// </remarks>
    [HttpGet("by-tag-id/{tagId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleByTagId(long tagId, [FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetMultipleByTagId method for Tag ID {tagId} with Page = {page}, PageLength = {pageLength}.");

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
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogGeneralInfo($"Fetching paginated TodoTasks for Tag ID {tagId}.");

                var pagedTodoTask = await this.todoTaskDatabaseService.GetAllTodoTasksByTagIdPaginatedAsync(tagId, page.Value, pageLength.Value);

                if (pagedTodoTask == null)
                {
                    this.logger.LogValidationFailed($"Tags by id {tagId} not found.");
                    return this.StatusCode(
                        StatusCodes.Status404NotFound,
                        ApiResponse.ErrorResponse($"Tags by id {tagId} not found!"));
                }

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTask.MapTo(t => t.MapToTodoTaskModel())));
            }

            this.logger.LogGeneralInfo($"Fetching unpaginated TodoTasks for Tag ID {tagId}.");

            var todoTasks = await this.todoTaskDatabaseService.GetAllTodoTasksByTagIdAsync(tagId);

            if (todoTasks == null)
            {
                this.logger.LogValidationFailed($"Tags by id {tagId} not found.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Tags by id {tagId} not found!"));
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("Invalid page details were provided.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }

    /// <summary>
    /// Retrieves multiple TodoTasks associated with a specified tag name, with optional pagination.
    /// </summary>
    /// <param name="tagName">The name of the tag associated with the TodoTasks.</param>
    /// <param name="page">The page number for pagination (optional).</param>
    /// <param name="pageLength">The number of items per page for pagination (optional).</param>
    /// <returns>
    /// - 200 OK if the TodoTasks are successfully retrieved.<br/>
    /// - 400 BadRequest if the pagination parameters are invalid.<br/>
    /// - 404 NotFound if no TodoTasks are found for the given tag name.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint supports pagination for fetching TodoTasks based on tag name. If pagination parameters are provided, it will return a paginated result.
    /// </remarks>
    [HttpGet("by-tag/{tagName}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleByTagName(string tagName, [FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetMultipleByTagName method for Tag Name '{tagName}' with Page = {page}, PageLength = {pageLength}.");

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
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogGeneralInfo($"Fetching paginated TodoTasks for Tag Name '{tagName}'.");

                var pagedTodoTask = await this.todoTaskDatabaseService.GetAllTodoTasksByTagNamePaginatedAsync(tagName, page.Value, pageLength.Value);

                if (pagedTodoTask == null)
                {
                    this.logger.LogValidationFailed($"Tags by name {tagName} not found.");
                    return this.StatusCode(
                        StatusCodes.Status404NotFound,
                        ApiResponse.ErrorResponse($"Tags by name {tagName} not found!"));
                }

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTask.MapTo(t => t.MapToTodoTaskModel())));
            }

            this.logger.LogGeneralInfo($"Fetching unpaginated TodoTasks for Tag Name '{tagName}'.");

            var todoTasks = await this.todoTaskDatabaseService.GetAllTodoTasksByTagNameAsync(tagName);

            if (todoTasks == null)
            {
                this.logger.LogValidationFailed($"Tags by name {tagName} not found.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Tags by name {tagName} not found!"));
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("Invalid page details were provided.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }
}
