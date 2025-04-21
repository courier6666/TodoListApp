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

[Route("api/todotasktags")]
[ApiController]
public class TodoTaskTagController : ControllerBase
{
    private readonly ILogger<TodoTaskTagController> logger;

    private readonly ITodoTaskTagDatabaseService todoTaskTagDatabaseService;

    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly IAuthorizationService authorizationService;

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
