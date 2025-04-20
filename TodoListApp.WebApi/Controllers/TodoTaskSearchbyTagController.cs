using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.SharedFeatures.Models;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Factories;

namespace TodoListApp.WebApi.Controllers;
[Route("api/todotasks")]
[ApiController]
public class TodoTaskSearchbyTagController : ControllerBase
{
    private readonly ILogger<TodoTaskSearchbyTagController> logger;

    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    public TodoTaskSearchbyTagController(ILogger<TodoTaskSearchbyTagController> logger, ITodoTaskDatabaseService todoTaskDatabaseService)
    {
        this.logger = logger;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
    }

    [HttpGet("by-tag-id/{tagId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleByTagId(long tagId, [FromQuery] int? page, [FromQuery] int? pageLength)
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

                var pagedTodoTask = await this.todoTaskDatabaseService.GetAllTodoTasksByTagIdPaginatedAsync(tagId, page.Value, pageLength.Value);

                if (pagedTodoTask == null)
                {
                    return this.StatusCode(
                        StatusCodes.Status404NotFound,
                        ApiResponse.ErrorResponse($"Tags by id {tagId} not found!"));
                }

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTask.MapTo(t => t.MapToTodoTaskModel())));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTasks = await this.todoTaskDatabaseService.GetAllTodoTasksByTagIdAsync(tagId);

            if (todoTasks == null)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Tags by id {tagId} not found!"));
            }

            return this.Ok(ApiResponseFactory.SuccessResponse(todoTasks.Select(t => t.MapToTodoTaskModel())));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message, ex);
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

    [HttpGet("by-tag/{tagName}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleByTagName(string tagName, [FromQuery] int? page, [FromQuery] int? pageLength)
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

                var pagedTodoTask = await this.todoTaskDatabaseService.GetAllTodoTasksByTagNamePaginatedAsync(tagName, page.Value, pageLength.Value);

                if (pagedTodoTask == null)
                {
                    return this.StatusCode(
                        StatusCodes.Status404NotFound,
                        ApiResponse.ErrorResponse($"Tags by name {tagName} not found!"));
                }

                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoTask.MapTo(t => t.MapToTodoTaskModel())));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTasks = await this.todoTaskDatabaseService.GetAllTodoTasksByTagNameAsync(tagName);

            if (todoTasks == null)
            {
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Tags by name {tagName} not found!"));
            }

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
}
