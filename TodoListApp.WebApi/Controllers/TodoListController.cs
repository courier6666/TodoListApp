using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseDatabaseService todoListService;
    private readonly ILogger<TodoListController> logger;
    public TodoListController(ITodoListDatabaseDatabaseService todoListService,
        ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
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
            this.todoListService.Add(new TodoList()
            {
                Id = todoList.Id ?? 0, Title = todoList.Title, Description = todoList.Description,
            });

            this.todoListService.Save();

            this.logger.LogInformation("Request handled successfully at '{route}'.", this.Request.Path.Value);

            return await Task.
                FromResult(this.NoContent());
        }
        catch(DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.
                FromResult(this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while adding a new todo list!"));
        }
    }

    [HttpDelete("/{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add(int id)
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
                this.logger.LogInformation("Request handled successfully at '{route}'.", this.Request.Path.Value);
                return await Task.FromResult(this.NoContent());
            }

            return await Task.FromResult(this.NotFound());
        }
        catch(DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.
                FromResult(this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while deleting a todo list!"));
        }
    }

    [HttpPut("/{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add(int id, [FromBody]TodoListModel todolist)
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
                this.logger.LogInformation("Request handled successfully at '{route}'.", this.Request.Path.Value);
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
    public async Task<IActionResult> GetMultiple([FromQuery]int? page, [FromQuery]int? pageLength)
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
                this.logger.LogInformation("Request handled successfully at '{route}'.", this.Request.Path.Value);

                return this.Ok(await this.todoListService.
                    GetAtPageAsync(page.Value, pageLength.Value));
            }
            else
            {
                this.logger.LogInformation("Request handled successfully at '{route}'.", this.Request.Path.Value);

                return this.Ok(await this.todoListService.
                    GetAllAsync());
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        this.logger.LogInformation("Request handled successfully at '{route}'.", this.Request.Path.Value);

        return this.Ok(await this.todoListService.GetByIdAsync(id));
    }
}
