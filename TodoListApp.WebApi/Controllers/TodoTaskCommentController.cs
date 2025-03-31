using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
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

    public TodoTaskCommentController(ILogger<TodoTaskCommentController> logger, ITodoTaskCommentDatabaseService todoTaskCommentDatabaseService)
    {
        this.logger = logger;
        this.todoTaskCommentDatabaseService = todoTaskCommentDatabaseService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add(TodoTaskCommentModel todoTaskComment)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            await this.todoTaskCommentDatabaseService.AddAsync(todoTaskComment.MapToTodoTaskComment());
            await this.todoTaskCommentDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return await Task.FromResult(this.NoContent());
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                $"Task not found by id '{todoTaskComment.TaskId}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a new todo task comment!"));
        }
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            bool result = this.todoTaskCommentDatabaseService.DeleteById(id);
            await this.todoTaskCommentDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return await Task.FromResult(this.NoContent());
            }

            return await Task.FromResult(this.NotFound());
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while deleting a task comment!"));
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskCommentModel todoTaskComment)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            TodoTaskComment todoTaskCommentToUpdate = todoTaskComment.MapToTodoTaskComment();
            todoTaskCommentToUpdate.Id = id;

            bool result = this.todoTaskCommentDatabaseService.Update(todoTaskCommentToUpdate);

            await this.todoTaskCommentDatabaseService.SaveAsync();

            if (result)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return await Task.FromResult(this.NoContent());
            }

            return await Task.FromResult(this.NotFound());
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while updating a task comment!"));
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        var foundTodoTaskComment = await this.todoTaskCommentDatabaseService.GetByIdAsync(id);

        if (foundTodoTaskComment == null)
        {
            return this.NotFound($"Todo task comment by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoTaskComment.MapToTodoTaskCommentModel());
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTaskComments = await this.todoTaskCommentDatabaseService.GetAtPageAsync(page.Value, pageLength.Value);

                return this.Ok(pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskCommentModel()));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTaskComments = await this.todoTaskCommentDatabaseService.GetAllAsync();

            return this.Ok(todoTaskComments.Select(c => c.MapToTodoTaskCommentModel()));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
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

                return this.Ok(pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskCommentModel()));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTaskComments = await this.todoTaskCommentDatabaseService.GetAllCommentsForTaskAsync(taskId);

            if (todoTaskComments == null)
            {
                return this.NotFound($"Task not found by id '{taskId}'.");
            }

            return this.Ok(todoTaskComments.Select(c => c.MapToTodoTaskCommentModel()));
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }
}
