using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.MappingExtensions;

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

    [HttpGet("/by-tag-id/{tagId:long}/")]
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTask = await this.todoTaskDatabaseService.GetAllTodoTasksByTagIdPaginatedAsync(tagId, page.Value, pageLength.Value);

                if (pagedTodoTask == null)
                {
                    return this.NotFound();
                }

                return this.Ok(pagedTodoTask.MapTo(t => t.MapToTodoTaskModel()));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTasks = await this.todoTaskDatabaseService.GetAllTodoTasksByTagIdAsync(tagId);

            if (todoTasks == null)
            {
                return this.NotFound();
            }

            return this.Ok(todoTasks.Select(t => t.MapToTodoTaskModel()));

        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }

    [HttpGet("/by-tag/{tagName}/")]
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTask = await this.todoTaskDatabaseService.GetAllTodoTasksByTagNamePaginatedAsync(tagName, page.Value, pageLength.Value);

                if (pagedTodoTask == null)
                {
                    return this.NotFound();
                }

                return this.Ok(pagedTodoTask.MapTo(t => t.MapToTodoTaskModel()));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTasks = await this.todoTaskDatabaseService.GetAllTodoTasksByTagNameAsync(tagName);

            if (todoTasks == null)
            {
                return this.NotFound();
            }

            return this.Ok(todoTasks.Select(t => t.MapToTodoTaskModel()));

        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }
}
