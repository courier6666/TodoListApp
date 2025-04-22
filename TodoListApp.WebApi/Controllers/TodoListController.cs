using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Extensions;
using TodoListApp.SharedFeatures.Factories;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Interfaces.Exceptions;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Controller for managing to-do lists.
/// </summary>
[Route("api/todolists")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListService;

    private readonly IAuthorizationService authorizationService;

    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListService">Service to manage to-do list data.</param>
    /// <param name="authorizationService">Service to handle authorization logic.</param>
    /// <param name="logger">Logger instance to log events.</param>
    public TodoListController(
        ITodoListDatabaseService todoListService,
        IAuthorizationService authorizationService,
        ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
        this.authorizationService = authorizationService;
        this.logger = logger;
    }

    /// <summary>
    /// Adds a new to-do list for the authenticated user.
    /// </summary>
    /// <param name="todoList">The to-do list model containing details of the list to be added.</param>
    /// <returns>
    /// - 204 NoContent if the to-do list is successfully added.<br/>
    /// - 400 BadRequest if the input is null or the model state is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 500 InternalServerError if a database error occurs during the operation.<br/>
    /// </returns>
    /// <remarks>
    /// Requires authorization. This endpoint logs detailed information and error messages for tracing and debugging purposes.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Add(TodoListModel todoList)
    {
        this.logger.LogGeneralInfo("Entering Add method.");

        if (todoList == null)
        {
            this.logger.LogValidationFailed("Todo list is null.");
            this.ModelState.AddModelError("Todo list is null.", "Todo list is null!");
            return this.BadRequest(this.CreateValidationErrorResponse());
        }

        if (!this.ModelState.IsValid)
        {
            this.logger.LogValidationFailed(string.Join(", ", this.GetModelStateErrors()));
            return this.BadRequest(this.CreateValidationErrorResponse());
        }

        try
        {
            todoList.AuthorId = this.HttpContext.User.GetId() ?? 0;
            this.logger.LogGeneralInfo($"Adding a new todo list for user ID {todoList.AuthorId}.");

            await this.todoListService.AddAsync(todoList.MapToTodoList());
            await this.todoListService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while adding a new todo list.", ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.ErrorResponse("An error occurred while adding a new todo list!"));
        }
    }

    /// <summary>
    /// Deletes a specific to-do list by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the to-do list to be deleted.</param>
    /// <returns>
    /// - 204 No Content if the deletion is successful.<br/>
    /// - 400 Bad Request if the input is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to delete the to-do list.<br/>
    /// - 404 Not Found if the to-do list doesn't exist.<br/>
    /// - 500 Internal Server Error if the operation fails unexpectedly.
    /// </returns>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        this.logger.LogGeneralInfo($"Entering Delete method with ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoList with ID {id}.");
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                this.logger.LogValidationFailed($"Todo list with ID {id} not found.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
            }

            this.logger.LogGeneralInfo($"Checking authorization for user to delete TodoList with ID {id}.");
            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList))
            {
                this.logger.LogValidationFailed($"User is not authorized to delete TodoList with ID {id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"Todo list by id {id} is not allowed to be deleted by user with id {this.User.GetId() ?? 0}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to delete TodoList with ID {id}.");
            bool result = this.todoListService.DeleteById(id);
            await this.todoListService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"Todo list with ID {id} not found during deletion.");
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while deleting the TodoList with ID {id}.", ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, ApiResponse.ErrorResponse("An error occurred while deleting a new todo list!"));
        }
    }

    /// <summary>
    /// Updates an existing to-do list with the provided data.
    /// </summary>
    /// <param name="id">The unique identifier of the to-do list to update.</param>
    /// <param name="todolist">The updated to-do list model.</param>
    /// <returns>
    /// - 204 No Content if the update is successful.<br/>
    /// - 400 Bad Request if the input data is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to update the to-do list.<br/>
    /// - 404 Not Found if the to-do list doesn't exist.<br/>
    /// - 500 Internal Server Error if the update fails due to a server-side issue.
    /// </returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] TodoListModel todolist)
    {
        this.logger.LogGeneralInfo($"Entering Update method with ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoList with ID {id}.");
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                this.logger.LogValidationFailed($"Todo list with ID {id} not found.");
                return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
            }

            var todoList = todolist.MapToTodoList();
            todolist.Id = id;

            this.logger.LogGeneralInfo($"Checking authorization for user to update TodoList with ID {id}.");
            if (todoList.AuthorId != foundTodoList.AuthorId && !(await this.authorizationService.AuthorizeAsync(this.HttpContext.User, Policies.MustBeAdmin)).Succeeded)
            {
                this.logger.LogValidationFailed($"User is not authorized to update TodoList with ID {id}.");
                return this.StatusCode(StatusCodes.Status403Forbidden, ApiResponse.ErrorResponse($"Author of todo list by id {id} is not allowed to be updated by non-admin!"));
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                todoList,
                Policies.MustBeOwnerOfTodoList,
                Policies.MustBeEditorOfTodoList))
            {
                this.logger.LogValidationFailed($"User is not authorized to edit TodoList with ID {id}.");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"Todo list by id {id} is not allowed to be updated by user with id {this.User.GetId() ?? 0}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to update TodoList with ID {id}.");
            bool result = this.todoListService.Update(todoList);
            await this.todoListService.SaveAsync();

            if (result)
            {
                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.NoContent();
            }

            this.logger.LogValidationFailed($"Todo list with ID {id} not found during update.");
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while updating the TodoList with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while updating a new todo list!"));
        }
    }

    /// <summary>
    /// Retrieves multiple to-do lists, either paginated or all, depending on the query parameters.
    /// </summary>
    /// <param name="page">The page number to retrieve (optional).</param>
    /// <param name="pageLength">The number of items per page (optional).</param>
    /// <returns>
    /// - 200 OK with a list of to-do lists if retrieval is successful.<br/>
    /// - 400 Bad Request if the pagination parameters are invalid.
    /// </returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultiple([FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo("Entering GetMultiple method.");

        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Either both page and pageLength must be provided or neither.");
            this.ModelState.AddModelError("Not full page details.", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number incorrect.", "Page number is less than or equal zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length incorrect.", "Page length is less than or equal zero!");
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogGeneralInfo($"Fetching paginated TodoLists for page {page} with page length {pageLength}.");
                var pagedTodoLists = await this.todoListService.GetAtPageAsync(page.Value, pageLength.Value);

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoLists.MapTo(t => t.MapToTodoListModel())));
            }
            else
            {
                this.logger.LogGeneralInfo("Fetching all TodoLists.");
                var todoLists = await this.todoListService.GetAllAsync();

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(todoLists.Select(t => t.MapToTodoListModel())));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred("An error occurred while fetching TodoLists due to invalid page details.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }

    /// <summary>
    /// Retrieves multiple to-do lists for a specific user, with optional pagination.
    /// </summary>
    /// <param name="userId">The unique identifier of the user whose to-do lists should be retrieved.</param>
    /// <param name="page">Optional. The page number for pagination.</param>
    /// <param name="pageLength">Optional. The number of items per page for pagination.</param>
    /// <returns>
    /// - 200 OK with a list of to-do lists for the specified user.<br/>
    /// - 400 Bad Request if pagination parameters are incomplete or invalid.
    /// </returns>
    [HttpGet("of-user/{userId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleOfUser(long userId, [FromQuery] int? page, [FromQuery] int? pageLength)
    {
        this.logger.LogGeneralInfo($"Entering GetMultipleOfUser method for user ID {userId}.");

        if (page == null ^ pageLength == null)
        {
            this.logger.LogValidationFailed("Page details are incomplete. Either both page and pageLength must be provided or neither.");
            this.ModelState.AddModelError("Not full page details.", "Page details must be full or empty!");
        }

        if (page <= 0)
        {
            this.logger.LogValidationFailed("Page number is less than or equal to zero.");
            this.ModelState.AddModelError("Page number incorrect.", "Page number is less than or equal zero!");
        }

        if (pageLength <= 0)
        {
            this.logger.LogValidationFailed("Page length is less than or equal to zero.");
            this.ModelState.AddModelError("Page length incorrect.", "Page length is less than or equal zero!");
        }

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            if (page != null && pageLength != null)
            {
                this.logger.LogGeneralInfo($"Fetching paginated TodoLists for user ID {userId}, page {page}, and page length {pageLength}.");
                var pagedTodoLists = await this.todoListService.GetAllOfUserByIdPaginatedAsync(userId, page.Value, pageLength.Value);

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(pagedTodoLists.MapTo(t => t.MapToTodoListModel())));
            }
            else
            {
                this.logger.LogGeneralInfo($"Fetching all TodoLists for user ID {userId}.");
                var todoLists = await this.todoListService.GetAllOfUserByIdAsync(userId);

                this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
                return this.Ok(ApiResponseFactory.SuccessResponse(todoLists.Select(t => t.MapToTodoListModel())));
            }
        }
        catch (ArgumentException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while fetching TodoLists for user ID {userId} due to invalid page details.", ex);
            this.ModelState.AddModelError("Invalid page details.", "Provided invalid page details!");
            var errorDetails = this.CreateValidationErrorResponse();

            return this.BadRequest(errorDetails);
        }
    }

    /// <summary>
    /// Retrieves a to-do list by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the to-do list to retrieve.</param>
    /// <returns>
    /// - 200 OK with the requested to-do list.<br/>
    /// - 400 Bad Request if the request is invalid.<br/>
    /// - 404 Not Found if the to-do list does not exist.
    /// </returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListModel>> GetById(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetById method with ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve TodoList with ID {id}.");
        var foundTodoList = await this.todoListService.GetByIdAsync(id);

        if (foundTodoList == null)
        {
            this.logger.LogValidationFailed($"Todo list with ID {id} not found.");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoList.MapToTodoListModel()));
    }

    /// <summary>
    /// Retrieves a to-do list along with its associated tasks.
    /// </summary>
    /// <param name="id">The unique identifier of the to-do list to retrieve.</param>
    /// <returns>
    /// - 200 OK with the to-do list and its tasks.<br/>
    /// - 400 Bad Request if the request is invalid.<br/>
    /// - 404 Not Found if the to-do list does not exist.
    /// </returns>
    [HttpGet("{id:long}/with-tasks")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListModel>> GetWithTasksById(int id)
    {
        this.logger.LogGeneralInfo($"Entering GetWithTasksById method with ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        this.logger.LogGeneralInfo($"Attempting to retrieve TodoList with tasks for ID {id}.");
        var foundTodoList = await this.todoListService.GetByIdIncludingTasksAsync(id);

        if (foundTodoList == null)
        {
            this.logger.LogValidationFailed($"Todo list with ID {id} not found.");
            return this.StatusCode(StatusCodes.Status404NotFound, ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
        }

        this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
        return this.Ok(ApiResponseFactory.SuccessResponse(foundTodoList.MapToTodoListModel()));
    }

    /// <summary>
    /// Adds an editor to an existing to-do list.
    /// </summary>
    /// <param name="id">The unique identifier of the to-do list.</param>
    /// <param name="editorId">The unique identifier of the user to be added as an editor.</param>
    /// <returns>
    /// - 204 No Content if the editor is added successfully.<br/>
    /// - 400 Bad Request if the request is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to modify the to-do list.<br/>
    /// - 404 Not Found if the to-do list or editor does not exist.<br/>
    /// - 500 Internal Server Error if an error occurs while processing the request.
    /// </returns>
    [HttpPost("{id:long}/editors/{editorId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> AddEditorToTodoListAsync(long id, long editorId)
    {
        this.logger.LogGeneralInfo($"Entering AddEditorToTodoListAsync method for TodoList ID {id} and Editor ID {editorId}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoList with ID {id}.");
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                this.logger.LogValidationFailed($"Todo list with ID {id} not found.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
            }

            this.logger.LogGeneralInfo($"Checking authorization for user to add editors to TodoList with ID {id}.");
            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList))
            {
                this.logger.LogValidationFailed($"User with ID {this.User.GetId() ?? 0} is not authorized to add editors to TodoList with ID {id}.");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"User with id {this.User.GetId() ?? 0} is not allowed to add editors to todo list by id {id}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to add Editor with ID {editorId} to TodoList with ID {id}.");
            await this.todoListService.AddEditorToTodoListAsync(id, editorId);
            await this.todoListService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            this.logger.LogValidationFailed($"Entity not found: {ex.Message}");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse(ex.Message));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while adding Editor with ID {editorId} to TodoList with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while adding editor to todo list!"));
        }
    }

    /// <summary>
    /// Removes an editor from the specified TodoList.
    /// </summary>
    /// <param name="id">The ID of the TodoList from which the editor will be removed.</param>
    /// <param name="editorId">The ID of the editor to remove from the TodoList.</param>
    /// <returns>
    /// - 204 No Content if the editor was successfully removed.<br/>
    /// - 400 Bad Request if the input data is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 403 Forbidden if the user is not authorized to modify the TodoList.<br/>
    /// - 404 Not Found if the TodoList or editor does not exist.<br/>
    /// - 500 Internal Server Error if an error occurs during the operation.
    /// </returns>
    [HttpDelete("{id:long}/editors/{editorId:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> RemoveEditorFromTodoListAsync(long id, long editorId)
    {
        this.logger.LogGeneralInfo($"Entering RemoveEditorFromTodoListAsync method for TodoList ID {id} and Editor ID {editorId}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve TodoList with ID {id}.");
            var foundTodoList = await this.todoListService.GetByIdAsync(id);

            if (foundTodoList == null)
            {
                this.logger.LogValidationFailed($"Todo list with ID {id} not found.");
                return this.StatusCode(
                    StatusCodes.Status404NotFound,
                    ApiResponse.ErrorResponse($"Todo list by id {id} not found!"));
            }

            this.logger.LogGeneralInfo($"Checking authorization for user to remove editors from TodoList with ID {id}.");
            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoList,
                Policies.MustBeOwnerOfTodoList))
            {
                this.logger.LogValidationFailed($"User with ID {this.User.GetId() ?? 0} is not authorized to remove editors from TodoList with ID {id}.");
                return this.StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse.ErrorResponse($"User with id {this.User.GetId() ?? 0} is not allowed to remove editors from todo list by id {id}!"));
            }

            this.logger.LogGeneralInfo($"Attempting to remove Editor with ID {editorId} from TodoList with ID {id}.");
            await this.todoListService.RemoveEditorFromTodoListAsync(id, editorId);
            await this.todoListService.SaveAsync();

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            this.logger.LogValidationFailed($"Entity not found: {ex.Message}");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse(ex.Message));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while removing Editor with ID {editorId} from TodoList with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while removing editor from todo list!"));
        }
    }

    /// <summary>
    /// Checks whether a specific user has editing rights for a given TodoList.
    /// </summary>
    /// <param name="id">The ID of the TodoList to check.</param>
    /// <param name="userId">The ID of the user whose permissions are being verified.</param>
    /// <returns>
    /// - 200 OK with the result indicating whether the user has editing rights.<br/>
    /// - 400 Bad Request if the request data is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 404 Not Found if the TodoList does not exist.<br/>
    /// - 500 Internal Server Error if an error occurs during the check.
    /// </returns>
    [HttpGet("{id:long}/editors/is-editor")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> IsAllowedToEditListByUser(long id, [FromQuery] long userId)
    {
        this.logger.LogGeneralInfo($"Entering IsAllowedToEditListByUser method for TodoList ID {id} and User ID {userId}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Checking if User ID {userId} is allowed to edit TodoList with ID {id}.");
            var result = await this.todoListService.IsAllowedToEditListByUserAsync(id, userId);

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(result));
        }
        catch (EntityNotFoundException ex)
        {
            this.logger.LogValidationFailed($"Entity not found: {ex.Message}");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse(ex.Message));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while checking if User ID {userId} is allowed to edit TodoList with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while checking editor access for user!"));
        }
    }

    /// <summary>
    /// Checks whether multiple users have editing rights for a given TodoList.
    /// </summary>
    /// <param name="id">The ID of the TodoList to check.</param>
    /// <param name="userIds">An array of user IDs whose editing permissions will be checked.</param>
    /// <returns>
    /// - 200 OK with the result indicating which users have editing rights.<br/>
    /// - 400 Bad Request if the request data is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 404 Not Found if the TodoList does not exist.<br/>
    /// - 500 Internal Server Error if an error occurs during the check.
    /// </returns>
    [HttpGet("{id:long}/editors/are-editors")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> AreAllowedToEditListByUsers(long id, [FromQuery] long[] userIds)
    {
        this.logger.LogGeneralInfo($"Entering AreAllowedToEditListByUsers method for TodoList ID {id} and User IDs {string.Join(", ", userIds)}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Checking if users {string.Join(", ", userIds)} are allowed to edit TodoList with ID {id}.");
            var result = await this.todoListService.AreAllowedToEditListByUsersAsync(id, userIds);

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(result));
        }
        catch (EntityNotFoundException ex)
        {
            this.logger.LogValidationFailed($"Entity not found: {ex.Message}");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse(ex.Message));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while checking if users {string.Join(", ", userIds)} are allowed to edit TodoList with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while checking editor access for users!"));
        }
    }

    /// <summary>
    /// Retrieves a list of editors assigned to a specific TodoList.
    /// </summary>
    /// <param name="id">The ID of the TodoList to retrieve editors for.</param>
    /// <returns>
    /// - 200 OK with a list of editors associated with the TodoList.<br/>
    /// - 400 Bad Request if the input is invalid.<br/>
    /// - 401 Unauthorized if the user is not authenticated.<br/>
    /// - 404 Not Found if the TodoList does not exist.<br/>
    /// - 500 Internal Server Error if an error occurs while retrieving the data.
    /// </returns>
    [HttpGet("{id:long}/editors")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> GetEditorsOfTodoListById(long id)
    {
        this.logger.LogGeneralInfo($"Entering GetEditorsOfTodoListById method for TodoList ID {id}.");

        if (!this.ModelState.IsValid)
        {
            var errors = string.Join(", ", this.GetModelStateErrors());
            this.logger.LogValidationFailed(errors);
            var errorDetails = this.CreateValidationErrorResponse();
            return this.BadRequest(errorDetails);
        }

        try
        {
            this.logger.LogGeneralInfo($"Attempting to retrieve editors for TodoList with ID {id}.");
            var result = await this.todoListService.GetEditorsOfTodoListByIdAsync(id);

            this.logger.LogRequestHandledSuccessfully(this.Request.Path.Value!);
            return this.Ok(ApiResponseFactory.SuccessResponse(result));
        }
        catch (EntityNotFoundException ex)
        {
            this.logger.LogValidationFailed($"Entity not found: {ex.Message}");
            return this.StatusCode(
                StatusCodes.Status404NotFound,
                ApiResponse.ErrorResponse(ex.Message));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogErrorOccurred($"An error occurred while retrieving editors for TodoList with ID {id}.", ex);
            return this.StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.ErrorResponse("An error occurred while retrieving editors for the todo list!"));
        }
    }
}
