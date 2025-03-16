using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Controllers;
[Route("api/todotask")]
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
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
            return await Task.
                FromResult(this.StatusCode(StatusCodes.Status400BadRequest, $"Status not found by id '{todoList.StatusId}'!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return await Task.
                FromResult(this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while adding a new todo list!"));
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            bool result = this.todoTaskDatabaseService.DeleteById(id);
            this.todoTaskDatabaseService.Save();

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
            return await Task.
                FromResult(this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while deleting a todo list!"));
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            TodoTask todoTaskToUpdate = todoTask.MapToTodoTask();
            todoTaskToUpdate.Id = id;

            bool result = this.todoTaskDatabaseService.Update(todoTaskToUpdate);

            this.todoTaskDatabaseService.Save();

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
            return await Task.
                FromResult(this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while updating a todo task!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var result = await this.todoTaskDatabaseService.ChangeTaskStatusAsync(id, statusId);

        if (!result)
        {
            return this.NotFound($"Todo task by id '{id}' could not be found or status of task by id '{statusId}' could not be found!");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.NoContent();
    }
}
