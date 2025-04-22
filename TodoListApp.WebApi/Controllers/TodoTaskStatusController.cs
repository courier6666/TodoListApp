using Microsoft.AspNetCore.Mvc;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Controller responsible for handling TodoTask status related requests.
/// </summary>
/// <remarks>
/// This controller provides endpoints to retrieve and manage TodoTask statuses. It interacts with the ITodoTaskStatusDatabaseService to fetch status data.
/// </remarks>
[Route("api/todotaskstatuses")]
[ApiController]
public class TodoTaskStatusController : ControllerBase
{
    private readonly ITodoTaskStatusDatabaseService todoTaskStatusDatabaseService;

    private readonly ILogger<TodoTaskStatusController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskStatusController"/> class.
    /// </summary>
    /// <param name="logger">Logger for logging actions and errors in the controller.</param>
    /// <param name="todoTaskStatusDatabaseService">Service for interacting with TodoTask statuses in the database.</param>
    /// <remarks>
    /// This constructor initializes the controller with the necessary services, including a logger for diagnostics and the database service for fetching TodoTask statuses.
    /// </remarks>
    public TodoTaskStatusController(ILogger<TodoTaskStatusController> logger, ITodoTaskStatusDatabaseService todoTaskStatusDatabaseService)
    {
        this.logger = logger;
        this.todoTaskStatusDatabaseService = todoTaskStatusDatabaseService;
    }

    /// <summary>
    /// Retrieves all TodoTask statuses from the database.
    /// </summary>
    /// <returns>
    /// - 200 OK if the task statuses are successfully retrieved.<br/>
    /// - 400 BadRequest if the model state is invalid.<br/>
    /// </returns>
    /// <remarks>
    /// This endpoint logs the process of retrieving all TodoTask statuses and checks the model state for validity before performing the retrieval.
    /// </remarks>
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
