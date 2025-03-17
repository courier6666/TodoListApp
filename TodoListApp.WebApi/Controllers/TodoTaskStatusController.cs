using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Controllers;
[Route("api/todotaskstatuses")]
[ApiController]
public class TodoTaskStatusController : ControllerBase
{
    private readonly ITodoTaskStatusDatabaseService todoTaskStatusDatabaseService;

    private readonly ILogger<TodoTaskStatusController> logger;

    public TodoTaskStatusController(ILogger<TodoTaskStatusController> logger, ITodoTaskStatusDatabaseService todoTaskStatusDatabaseService)
    {
        this.logger = logger;
        this.todoTaskStatusDatabaseService = todoTaskStatusDatabaseService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TodoTaskStatusModel>>> GetAll()
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors).Select(e => e.ErrorMessage));
        }

        var taskStatuses =
            (await this.todoTaskStatusDatabaseService.GetAllAsync()).Select(s => new TodoTaskStatusModel()
            {
                Id = s.Id,
                Status = s.Status,
            });

        return this.Ok(taskStatuses);
    }
}
