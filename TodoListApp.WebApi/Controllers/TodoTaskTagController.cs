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
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Controller responsible for handling TodoTask tag related requests.
/// </summary>
/// <remarks>
/// This controller provides endpoints to retrieve, manage, and assign tags to TodoTasks. It interacts with services to fetch tag and task data,
/// as well as to handle authorization logic.
/// </remarks>
[Route("api/todotasktags")]
[ApiController]
public class TodoTaskTagController : ControllerBase
{
    private readonly ILogger<TodoTaskTagController> logger;

    private readonly ITodoTaskTagDatabaseService todoTaskTagDatabaseService;

    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly IAuthorizationService authorizationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskTagController"/> class.
    /// </summary>
    /// <param name="logger">Logger for logging actions and errors in the controller.</param>
    /// <param name="todoTaskTagDatabaseService">Service for interacting with TodoTask tags in the database.</param>
    /// <param name="todoTaskDatabaseService">Service for interacting with TodoTasks in the database.</param>
    /// <param name="authorizationService">Service for handling authorization logic related to TodoTasks and tags.</param>
    /// <remarks>
    /// This constructor initializes the controller with the necessary services, including logging, tag handling, task handling, and authorization services.
    /// </remarks>
    public TodoTaskTagController(
        ILogger<TodoTaskTagController> logger,
        ITodoTaskTagDatabaseService todoTaskTagDatabaseService,
        ITodoTaskDatabaseService todoTaskDatabaseService,
        IAuthorizationService authorizationService)
    {
        this.logger = logger;
        this.todoTaskTagDatabaseService = todoTaskTagDatabaseService;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.authorizationService = authorizationService;
    }

    /// <summary>
    /// Adds a new TodoTask tag to the database.
    /// </summary>
    /// <param name="todoTaskTag">The TodoTaskTag model containing the tag details to be added.</param>
    /// <returns>
    /// - 204 NoContent if the tag is successfully added.<br/>
    /// - 400 BadRequest if the tag is null or the model state is invalid.<br/>
    /// - 500 InternalServerError if there is an error during the add process.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint checks if the tag already exists before adding it to the database. If the tag exists, a validation error is returned.
    /// The operation is logged at various points to track the process and any errors.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> Add(TodoTaskTagModel todoTaskTag)
    {
        this.logger.LogGeneralInfo("Entering Add method for TodoTaskTag.");

        if (todoTaskTag == null)
        {
            this.logger.LogValidationFailed("Todo task tag is null.");
            this.ModelState.AddModelError("Todo task tag is null!", "Todo task tag is null!");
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
            this.logger.LogGeneralInfo($"Checking if a tag with the name '{todoTaskTag.TagName}' already exists.");
            var foundTag = await this.todoTaskTagDatabaseService.GetByTagNameAsync(todoTaskTag.TagName);
            if (foundTag != null)
            {
                this.logger.LogValidationFailed($"Tag with name '{todoTaskTag.TagName}' already exists.");
                this.ModelState.AddModelError("Tag already exists.", $"Tag already exists with such name - '{todoTaskTag.TagName}'.");
                var errorDetails = this.CreateValidationErrorResponse();
                return this.BadRequest(errorDetails);
            }

            this.logger.LogGeneralInfo($"Adding new tag with name '{todoTaskTag.TagName}'.");
            await this.todoTaskTagDatabaseService.AddAsync(new TodoTaskTag
            {
                Id = todoTaskTag.Id ?? 0,
                TagName = todoTaskTag.TagName,
            });

            await this.todoTaskTagDatabaseService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while adding a new TodoTaskTag.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while adding a new todo task tag!"));
        }
    }

    /// <summary>
    /// Deletes a TodoTask tag from the database by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to be deleted.</param>
    /// <returns>
    /// - 204 NoContent if the tag is successfully deleted.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the tag with the specified ID is not found.<br/>
    /// - 500 InternalServerError if there is an error during the delete process.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint checks if the tag exists before attempting to delete it. If the tag does not exist, a 404 error is returned.
    /// The operation is logged for auditing and troubleshooting purposes.
    /// </remarks>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    [Authorize(Policy = Policies.MustBeAdmin)]
    public async Task<IActionResult> Delete(int id)
    {
        this.logger.LogGeneralInfo($"Entering Delete method for TodoTaskTag ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to delete TodoTaskTag with ID {id}.");
            bool result = this.todoTaskTagDatabaseService.DeleteById(id);
            await this.todoTaskTagDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"TodoTaskTag not found by ID {id}.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Tag by id {id} not found!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while deleting TodoTaskTag with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while deleting a todo task tag!"));
        }
    }

    /// <summary>
    /// Updates the details of an existing TodoTask tag in the database.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to be updated.</param>
    /// <param name="todoTaskTag">The TodoTaskTag model containing the updated tag details.</param>
    /// <returns>
    /// - 204 NoContent if the tag is successfully updated.<br/>
    /// - 400 BadRequest if the model state is invalid or the tag is null.<br/>
    /// - 404 NotFound if the tag with the specified ID is not found.<br/>
    /// - 500 InternalServerError if there is an error during the update process.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint checks if the tag exists before updating it. If a tag with the same name already exists, it returns a validation error.
    /// The operation is logged at various stages to ensure traceability and error handling.
    /// </remarks>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    [Authorize(Policy = Policies.MustBeAdmin)]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskTagModel todoTaskTag)
    {
        this.logger.LogGeneralInfo($"Entering Update method with ID {id}.");

        if (todoTaskTag == null)
        {
            var errorDetails = this.CreateValidationErrorResponse();
            this.logger.LogValidationFailed("Todo task tag is null.");
            this.ModelState.AddModelError("Todo task tag is null.", "Todo task tag is null!");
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
            this.logger.LogGeneralInfo($"Attempting to update Tag with ID {id}.");
            this.logger.LogGeneralInfo($"Attempting to retrieve Tag with Name {todoTaskTag.TagName}.");
            var foundTag = await this.todoTaskTagDatabaseService.GetByTagNameAsync(todoTaskTag.TagName);
            if (foundTag != null)
            {
                this.logger.LogValidationFailed($"Todo task tag with Name {todoTaskTag.TagName} already exists.");
                var errorDetails = this.CreateValidationErrorResponse();

                return this.BadRequest(errorDetails);
            }

            bool result = this.todoTaskTagDatabaseService.Update(new TodoTaskTag()
            {
                Id = id,
                TagName = todoTaskTag.TagName,
            });

            await this.todoTaskTagDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"Tag by id {id} not found!");

            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Tag by id {id} not found!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while updating the Tag with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while updating a todo task tag!"));
        }
    }

    /// <summary>
    /// Retrieves a TodoTaskTag by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to retrieve.</param>
    /// <returns>
    /// - 200 OK if the TodoTaskTag is found.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the TodoTaskTag with the specified ID is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint retrieves a TodoTaskTag based on the provided ID. It checks for model validity, retrieves the tag from the database, and handles potential errors.
    /// </remarks>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskTagModel>> GetById(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetById method with ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve Tag with ID {id}.");
        var foundTodoTaskTag = await this.todoTaskTagDatabaseService.GetByIdAsync(id);

        if (foundTodoTaskTag == null)
        {
            this.logger.LogValidationFailed($"Tag by id {id} not found!");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Tag by id {id} not found!"));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskTag.MapToTodoTaskTagModel()));
    }

    /// <summary>
    /// Retrieves a TodoTaskTag by its name.
    /// </summary>
    /// <param name="tagName">The name of the TodoTaskTag to retrieve.</param>
    /// <returns>
    /// - 200 OK if the TodoTaskTag is found.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the TodoTaskTag with the specified name is not found.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint retrieves a TodoTaskTag based on the provided name. It checks for model validity, retrieves the tag from the database, and handles potential errors.
    /// </remarks>
    [HttpGet("byname/{tagName}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskTagModel>> GetByName(string tagName)
    {
        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve Tag with Name {tagName}.");
        var foundTodoTaskTag = await this.todoTaskTagDatabaseService.GetByTagNameAsync(tagName);

        if (foundTodoTaskTag == null)
        {
            this.logger.LogValidationFailed($"Todo task tag by name '{tagName}' not found.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task tag by name '{tagName}' not found."));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskTag.MapToTodoTaskTagModel()));
    }

    /// <summary>
    /// Retrieves a paged list of TodoTaskTags or all TodoTaskTags if pagination parameters are not provided.
    /// </summary>
    /// <param name="page">The page number for pagination (optional).</param>
    /// <param name="pageLength">The number of items per page for pagination (optional).</param>
    /// <returns>
    /// - 200 OK if the TodoTaskTags are successfully retrieved.<br/>
    /// - 400 BadRequest if the model state is invalid or if pagination details are incorrect.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint retrieves a list of TodoTaskTags with optional pagination. It validates the pagination parameters and retrieves the tags from the database.
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetMultiple.");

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
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);

                var pagedTodoTaskTags = await this.todoTaskTagDatabaseService.GetAtPageAsync(page.Value, pageLength.Value);

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTaskTags.MapTo(t => t.MapToTodoTaskTagModel())));
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);

            var todoTaskTags = await this.todoTaskTagDatabaseService.GetAllAsync();

            return this.Ok(ApiResponseFactory.SuccessResponse(todoTaskTags.Select(t => t.MapToTodoTaskTagModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while fetching TodoLists due to invalid page details.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }

    /// <summary>
    /// Adds a new tag to a TodoTask, linking the tag to the specified task by its ID.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask to which the tag is being added.</param>
    /// <param name="todoTaskTag">The TodoTaskTag model containing the tag details to be added.</param>
    /// <returns>
    /// - 204 NoContent if the tag is successfully added to the task.<br/>
    /// - 400 BadRequest if the model state is invalid or the tag is null.<br/>
    /// - 403 Forbidden if the user is not authorized to update the task.<br/>
    /// - 404 NotFound if the task with the specified ID is not found.<br/>
    /// - 500 InternalServerError if an error occurs while adding the tag.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint adds a new tag to an existing to-do task. It checks if the task exists and if the user is authorized to modify the task's tags.
    /// </remarks>
    [HttpPost("/api/todotasks/{taskId:long}/todotasktags")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> AddNewTagToTodoTask(long taskId, [FromBody] TodoTaskTagModel todoTaskTag)
    {
        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to add new Tag to task with ID {taskId}.");

            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(taskId);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                this.logger.LogValidationFailed($"User by id {this.User.GetId() ?? 0} is not allowed to update task tags by id {taskId}!");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task tags by id {taskId}!"));
            }

            var result = await this.todoTaskTagDatabaseService.AddNewTagToTodoTaskAsync(todoTaskTag.MaptToTodoTaskTag(), taskId);
            if (result == ModifyTodoTaskTagsResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            await this.todoTaskTagDatabaseService.SaveAsync();
            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occured while adding a todo task tag to a task!", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while adding a todo task tag to a task!"));
        }
    }

    /// <summary>
    /// Adds an existing tag to a TodoTask, linking the tag by its ID to the specified task.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask to which the tag is being added.</param>
    /// <param name="tagId">The ID of the tag to be added to the task.</param>
    /// <returns>
    /// - 204 NoContent if the tag is successfully added to the task.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 403 Forbidden if the user is not authorized to update the task.<br/>
    /// - 404 NotFound if the task or the tag is not found.<br/>
    /// - 500 InternalServerError if an error occurs while adding the tag.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint allows an existing tag to be added to a TodoTask. The task and tag IDs are validated, and authorization is checked.
    /// </remarks>
    [HttpPost("/api/todotasks/{taskId:long}/todotasktags/{tagId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> AddExistingTagToTodoTask(long taskId, long tagId)
    {
        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to add existing Tag to task with ID {taskId}.");
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(taskId);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                this.logger.LogValidationFailed($"User by id {this.User.GetId() ?? 0} is not allowed to update task tags by id {taskId}!");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task tags by id {taskId}!"));
            }

            var result = await this.todoTaskTagDatabaseService.AddExistingTagToTodoTaskAsync(tagId, taskId);
            if (result == ModifyTodoTaskTagsResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            if (result == ModifyTodoTaskTagsResult.TagNotFound)
            {
                this.logger.LogValidationFailed($"Tag by id {tagId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Tag by id {tagId} not found!"));
            }

            await this.todoTaskTagDatabaseService.SaveAsync();
            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occured while adding a todo task tag to a task!", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while adding a todo task tag to a task!"));
        }
    }

    /// <summary>
    /// Removes a tag from a TodoTask by unlinking the tag from the task using the specified tag ID and task ID.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask from which the tag is being removed.</param>
    /// <param name="tagId">The ID of the tag to be removed from the task.</param>
    /// <returns>
    /// - 204 NoContent if the tag is successfully removed from the task.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 403 Forbidden if the user is not authorized to update the task.<br/>
    /// - 404 NotFound if the task or the tag is not found.<br/>
    /// - 500 InternalServerError if an error occurs while removing the tag.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint removes a tag from a TodoTask. It checks if the task and tag exist and verifies the user's authorization before proceeding.
    /// </remarks>
    [HttpDelete("/api/todotasks/{taskId:long}/todotasktags/{tagId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> RemoveTagFromTodoTask(long taskId, long tagId)
    {
        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to remove Tag from task with ID {taskId}.");
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(taskId);

            if (foundTodoTask == null)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                this.logger.LogValidationFailed($"User by id {this.User.GetId() ?? 0} is not allowed to update task tags by id {taskId}!");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"User by id {this.User.GetId() ?? 0} is not allowed to update task tags by id {taskId}!"));
            }

            var result = await this.todoTaskTagDatabaseService.RemoveTagFromTodoTaskAsync(tagId, taskId);
            if (result == ModifyTodoTaskTagsResult.TaskNotFound)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            if (result == ModifyTodoTaskTagsResult.TagNotFound)
            {
                this.logger.LogValidationFailed($"Tag by id {tagId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Tag by id {tagId} not found!"));
            }

            await this.todoTaskTagDatabaseService.SaveAsync();
            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occured while removing a todo task tag to a task!", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while removing a todo task tag to a task!"));
        }
    }

    /// <summary>
    /// Retrieves all tags assigned to a specific TodoTask.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask for which tags are being retrieved.</param>
    /// <returns>
    /// - 200 OK if the tags are successfully retrieved.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the TodoTask with the specified ID is not found.<br/>
    /// - 500 InternalServerError if there is an error while retrieving the tags.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint retrieves the list of tags that are currently assigned to the specified TodoTask.
    /// </remarks>
    [HttpGet("/api/todotasks/{taskId:long}/todotasktags")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllTagsOfTodoTask(long taskId)
    {
        this.logger.LogGeneralInfo($"Entering GetAllTagsOfTodoTask method with ID {taskId}.");
        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            var foundTodoTaskTags = await this.todoTaskTagDatabaseService.GetAssignedTagsForTaskAsync(taskId);

            if (foundTodoTaskTags == null)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);

            return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskTags.Select(t => t.MapToTodoTaskTagModel())));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occured while getting assigned tags a todo task!", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while getting assigned tags a todo task!"));
        }
    }

    /// <summary>
    /// Retrieves all tags that are not yet assigned to a specific TodoTask.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask for which unassigned tags are being retrieved.</param>
    /// <returns>
    /// - 200 OK if the unassigned tags are successfully retrieved.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// - 404 NotFound if the TodoTask with the specified ID is not found.<br/>
    /// - 500 InternalServerError if there is an error while retrieving the unassigned tags.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint retrieves the list of tags that are not yet assigned to the specified TodoTask.
    /// </remarks>
    [HttpGet("/api/todotasks/{taskId:long}/todotasktags/unassigned")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllUnassignedTagsOFTodoTask(long taskId)
    {
        this.logger.LogGeneralInfo($"Entering GetAllUnassignedTagsOFTodoTask method with ID {taskId}.");
        if (!this.ModelState.IsValid)
        {
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }

        try
        {
            var foundTodoTaskTags = await this.todoTaskTagDatabaseService.GetUnassignedTagsForTaskAsync(taskId);

            if (foundTodoTaskTags == null)
            {
                this.logger.LogValidationFailed($"Task by id {taskId} not found!");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Task by id {taskId} not found!"));
            }

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);

            return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskTags.Select(t => t.MapToTodoTaskTagModel())));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occured while getting unassigned tags a todo task!", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while getting unassigned tags a todo task!"));
        }
    }
}
