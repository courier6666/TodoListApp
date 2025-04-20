using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.SharedFeatures.Models;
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

        var taskStatuses =
            (await this.todoTaskStatusDatabaseService.GetAllAsync()).Select(s => new TodoTaskStatusModel()
            {
                Id = s.Id,
                Status = s.Status,
            });

        return this.Ok(ApiResponseFactory.SuccessResponse(taskStatuses));
    }
}
