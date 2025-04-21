using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.WebApi.Extensions;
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
        this.logger.LogGeneralInfo($"Entering GetAll method for task statuses.");

        if (!this.ModelState.IsValid)
        {
            var errorDetails = this.CreateValidationErrorResponse();
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve task statuses.");
        var taskStatuses =
            (await this.todoTaskStatusDatabaseService.GetAllAsync()).Select(s => new TodoTaskStatusModel()
            {
                Id = s.Id,
                Status = s.Status,
            });

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(taskStatuses));
    }
}
