using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Controllers;
[Route("api/todotaskcomments")]
[ApiController]
public class TodoTaskCommentController : ControllerBase
{
    private readonly ILogger<TodoTaskCommentController> logger;

    private readonly ITodoTaskCommentDatabaseService todoTaskCommentDatabaseService;

    private readonly IAuthorizationService authorizationService;

    public TodoTaskCommentController(ILogger<TodoTaskCommentController> logger, ITodoTaskCommentDatabaseService todoTaskCommentDatabaseService, IAuthorizationService authorizationService)
    {
        this.logger = logger;
        this.todoTaskCommentDatabaseService = todoTaskCommentDatabaseService;
        this.authorizationService = authorizationService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    public async Task<IActionResult> Add(TodoTaskCommentModel todoTaskComment)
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
            await this.todoTaskCommentDatabaseService.AddAsync(todoTaskComment.MapToTodoTaskComment());
            await this.todoTaskCommentDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Task not found by id '{todoTaskComment.TaskId}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while adding a new todo task comment!"));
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
            var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdWithTodoTaskAndTodoListAsync(id);

            if (foundTodoTaskComment == null)
            {
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTaskComment,
                Policies.MustBeOwnerOfTodoTaskComment))
            {
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"Todo task comment by id {id} is not allowed to be deleted by user with id {this.User.GetId() ?? 0}!"));
            }

            bool result = this.todoTaskCommentDatabaseService.DeleteById(id);
            await this.todoTaskCommentDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.NoContent();
            }

            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while deleting a task comment!"));
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskCommentModel todoTaskComment)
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
            ArgumentNullException.ThrowIfNull(todoTaskComment);

            var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdWithTodoTaskAndTodoListAsync(id);

            if (foundTodoTaskComment == null)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
            }

            if (foundTodoTaskComment.TaskId != todoTaskComment.TaskId)
            {
                this.ModelState.AddModelError("Task id mismatch.", "Todo task comment's task id must not be modified! Provide comment's original task id!");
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

            if (foundTodoTaskComment.AuthorId != todoTaskComment.AuthorId)
            {
                this.ModelState.AddModelError("Author id mismatch.", "Todo task comment's author id must not be modified! Provide comment's original author id!");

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

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTaskComment,
                Policies.MustBeOwnerOfTodoTaskComment))
            {
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"Todo task comment by id {id} is not allowed to be updated by user with id {this.User.GetId() ?? 0}!"));
            }

            TodoTaskComment todoTaskCommentToUpdate = todoTaskComment.MapToTodoTaskComment();
            todoTaskCommentToUpdate.Id = id;

            bool result = this.todoTaskCommentDatabaseService.Update(todoTaskCommentToUpdate);

            await this.todoTaskCommentDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.NoContent();
            }

            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occured while updating a task comment!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskCommentModel>> GetById(int id)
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

        var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdAsync(id);

        if (foundTodoTaskComment == null)
        {
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskComment.MapToTodoTaskCommentModel()));
    }

    [HttpGet("{id:long}/with-task-and-todolist")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskCommentModel>> GetByIdWithTodoTaskAndTodoList(int id)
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

        var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdWithTodoTaskAndTodoListAsync(id);

        if (foundTodoTaskComment == null)
        {
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo task comment not found by id '{id}'!"));
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoTaskComment.MapToTodoTaskCommentModel()));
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

                var pagedTodoTaskComments = await this.todoTaskCommentDatabaseService.GetAtPageAsync(page.Value, pageLength.Value);

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskCommentModel())));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTaskComments = await this.todoTaskCommentDatabaseService.GetAllAsync();

            return this.Ok(ApiResponseFactory.SuccessResponse(todoTaskComments.Select(c => c.MapToTodoTaskCommentModel())));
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

    [HttpGet("/api/todotasks/{taskId:long}/comments")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMultipleCommentsOfTask(long taskId, [FromQuery] int? page, [FromQuery] int? pageLength)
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

                var pagedTodoTaskComments = await this.todoTaskCommentDatabaseService.GetAllCommentsForTaskPaginatedAsync(taskId, page.Value, pageLength.Value);

                if (pagedTodoTaskComments == null)
                {
                    return this.NotFound($"Task not found by id '{taskId}'.");
                }

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskCommentModel())));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTaskComments = await this.todoTaskCommentDatabaseService.GetAllCommentsForTaskAsync(taskId);

            if (todoTaskComments == null)
            {
                return this.NotFound($"Task not found by id '{taskId}'.");
            }

            return this.Ok(ApiResponseFactory.SuccessResponse(todoTaskComments.Select(c => c.MapToTodoTaskCommentModel())));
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
