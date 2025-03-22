using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Controllers;

[Route("api/todotasks")]
[ApiController]
public class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly ILogger<TodoTaskController> logger;

    public TodoTaskController(ITodoTaskDatabaseService todoTaskDatabaseService, ILogger<TodoTaskController> logger)
    {
        this.logger = logger;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add(TodoTaskModel todoList)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            await this.todoTaskDatabaseService.AddAsync(todoList.MapToTodoTask());
            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return await Task.FromResult(this.NoContent());
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                $"Status not found by id '{todoList.StatusId}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a new todo task!"));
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
            bool result = this.todoTaskDatabaseService.DeleteById(id);
            await this.todoTaskDatabaseService.SaveAsync();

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
                "An error occured while deleting a todo task!"));
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskModel todoTask)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            TodoTask todoTaskToUpdate = todoTask.MapToTodoTask();
            todoTaskToUpdate.Id = id;

            bool result = this.todoTaskDatabaseService.Update(todoTaskToUpdate);

            await this.todoTaskDatabaseService.SaveAsync();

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
                "An error occured while updating a todo task!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskModel>> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        var foundTodoTask = await this.todoTaskDatabaseService.GetByIdAsync(id);

        if (foundTodoTask == null)
        {
            return this.NotFound($"Todo task by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoTask.MapToTodoTaskModel());
    }

    [HttpPatch("{id:long}/status/{statusId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeTaskStatusById(long id, long statusId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, statusId);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.NotFound($"Todo task by id '{id}' could not be found!");
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.NotFound($"Todo task status '{id}' could not be found!");
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                $"An error occured while changing task '{id}' status id to '{statusId}'!"));
        }
    }

    [HttpPatch("{id:long}/status")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeTaskStatusById(long id, [FromBody] TodoTaskStatusModel todoTaskStatusModel)
    {

        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, todoTaskStatusModel.Status);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.NotFound($"Todo task by id '{id}' could not be found!");
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.NotFound($"Todo task status '{id}' could not be found!");
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                $"An error occured while changing task '{id}' status to '{todoTaskStatusModel.Status}'!"));
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength, [FromQuery] string? title = null)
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

                var pagedTodoTasks = (title == null) ?
                    await this.todoTaskDatabaseService.GetAtPageAsync(page.Value, pageLength.Value) :
                    await this.todoTaskDatabaseService.GetAllTodoTasksByTitlePaginatedAsync(title, page.Value, pageLength.Value);

                return this.Ok(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel()));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTasks = (title == null) ?
                await this.todoTaskDatabaseService.GetAllAsync() :
                await this.todoTaskDatabaseService.GetAllTodoTasksByTitleAsync(title);

            return this.Ok(todoTasks.Select(t => t.MapToTodoTaskModel()));

        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }

    [HttpPatch("assigned/{assigneeId:long}/{taskId:long}/status")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeAssignedTaskStatus(long assigneeId, long taskId,
        [FromBody] TodoTaskStatusModel todoTaskStatusModel)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var result =
                await this.todoTaskDatabaseService.ChangeAssignedTaskStatusAsync(assigneeId, taskId,
                    todoTaskStatusModel.Status);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.NotFound($"Todo task by id '{taskId}' of assignee by id'{assigneeId}' could not be found!");
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.NotFound($"Todo task status by name '{todoTaskStatusModel.Status}' could not be found!");
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                $"An error occured while changing assignee's '{assigneeId}' task '{taskId}' status to '{todoTaskStatusModel.Status}'!"));
        }
    }

    [HttpPatch("assigned/{assigneeId:long}/{taskId:long}/status/{statusId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeAssignedTaskStatus(long assigneeId, long taskId, long statusId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var result =
                await this.todoTaskDatabaseService.ChangeAssignedTaskStatusAsync(assigneeId, taskId, statusId);

            if (result == ChangeTaskStatusResult.TaskNotFound)
            {
                return this.NotFound($"Todo task by id '{taskId}' of assignee by id'{assigneeId}' could not be found!");
            }

            if (result == ChangeTaskStatusResult.StatusNotFound)
            {
                return this.NotFound($"Todo task status by id '{statusId}' could not be found!");
            }

            await this.todoTaskDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                $"An error occured while changing assignee's '{assigneeId}' task '{taskId}' status id to '{statusId}'!"));
        }
    }

    [HttpGet("assigned/{assigneeId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleAssignedTasksWithFilter(long assigneeId, [FromQuery, Bind(Prefix = "")] TodoTaskFilter? todoTaskFilter, [FromQuery] int? page, [FromQuery] int? pageLength)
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

                var pagedTodoTasks = await this.todoTaskDatabaseService.GetAllFilteredAssignedTasksPaginatedAsync(assigneeId, todoTaskFilter, page.Value, pageLength.Value);

                return this.Ok(pagedTodoTasks.MapTo(t => t.MapToTodoTaskModel()));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoTasks = await this.todoTaskDatabaseService.GetAllFilteredAssignedTasksAsync(assigneeId, todoTaskFilter);

                return this.Ok(todoTasks.Select(t => t.MapToTodoTaskModel()));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }
}
