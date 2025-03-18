using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Controllers;
[Route("api/todolists")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListService;
    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;
    private readonly ILogger<TodoListController> logger;
    public TodoListController(ITodoListDatabaseService todoListService,
        ITodoTaskDatabaseService todoTaskDatabaseService,
        ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add(TodoListModel todoList)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            await this.todoListService.AddAsync(new TodoList()
            {
                Id = todoList.Id ?? 0,
                Title = todoList.Title,
                Description = todoList.Description,
            });

            await this.todoListService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return await Task.
                FromResult(this.NoContent());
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
            bool result = this.todoListService.DeleteById(id);
            this.todoListService.Save();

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
    public async Task<IActionResult> Update(int id, [FromBody] TodoListModel todolist)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            bool result = this.todoListService.Update(new TodoList()
            {
                Id = id,
                Title = todolist.Title,
                Description = todolist.Description,
            });

            this.todoListService.Save();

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
                FromResult(this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while updating a todo list!"));
        }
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoLists = await this.todoListService.GetAtPageAsync(page.Value, pageLength.Value);

                return this.Ok(pagedTodoLists.MapTo(t => t.MapToTodoListModel()));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoLists = await this.todoListService.GetAllAsync();

                return this.Ok(todoLists.Select(t => t.MapToTodoListModel()));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListModel>> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var foundTodoList = await this.todoListService.GetByIdAsync(id);

        if (foundTodoList == null)
        {
            return this.NotFound($"Todo list by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoList.MapToTodoListModel());
    }

    [HttpGet("{id:long}/with-tasks")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListModel>> GetWithTasksById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var foundTodoList = await this.todoListService.GetByIdIncludingTasksAsync(id);

        if (foundTodoList == null)
        {
            return this.NotFound($"Todo list by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoList.MapToTodoListModel());
    }

    [HttpGet("{id:long}/todotasks")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTasksOfTodoListById(int id, [FromQuery] int? page, [FromQuery] int? pageLength)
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
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var foundTodoList = await this.todoListService.GetByIdAsync(id);
        if (foundTodoList == null)
        {
            return this.NotFound($"Todo list by id '{id}' not found.");
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var pagedTodoTasksForTodoList = await this.todoTaskDatabaseService.GetAllTasksForTodoListPaginatedAsync(id, page.Value, pageLength.Value);

                if (pagedTodoTasksForTodoList == null)
                {
                    return this.NotFound($"Todo list by id '{id}' not found.");
                }

                return this.Ok(pagedTodoTasksForTodoList.MapTo(t => t.MapToTodoTaskModel()));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

                var todoTasksForTodoList = await this.todoTaskDatabaseService.GetAllTasksForTodoListAsync(id);

                if (todoTasksForTodoList == null)
                {
                    return this.NotFound($"Todo list by id '{id}' not found.");
                }

                return this.Ok(todoTasksForTodoList.Select(t => t.MapToTodoTaskModel()));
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
