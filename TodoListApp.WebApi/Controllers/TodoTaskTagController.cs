using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.MappingExtensions;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Controllers;

[Route("api/todotasktags")]
[ApiController]
public class TodoTaskTagController : ControllerBase
{
    private readonly ILogger<TodoTaskTagController> logger;

    private readonly ITodoTaskTagDatabaseService todoTaskTagDatabaseService;

    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;

    private readonly IAuthorizationService authorizationService;

    public TodoTaskTagController(
        ILogger<TodoTaskTagController> logger,
        ITodoTaskTagDatabaseService todoTaskTagDatabaseService,
        ITodoTaskDatabaseService todoTaskDatabaseService,
        IAuthorizationService authorizationService)
    {
        this.logger = logger;
        this.todoTaskTagDatabaseService = todoTaskTagDatabaseService;
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.authorizationService = authorizationService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize]
    public async Task<IActionResult> Add(TodoTaskTagModel todoTaskTag)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTag = await this.todoTaskTagDatabaseService.GetByTagNameAsync(todoTaskTag.TagName);
            if (foundTag != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.BadRequest($"Tag already exists with such name - '{todoTaskTag.TagName}'.");
            }

            await this.todoTaskTagDatabaseService.AddAsync(new TodoTaskTag()
            {
                Id = todoTaskTag.Id ?? 0,
                TagName = todoTaskTag.TagName,
            });

            await this.todoTaskTagDatabaseService.SaveAsync();

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message, ex);
            return this.StatusCode(StatusCodes.Status500InternalServerError, "An error occured while adding a new todo tag!");
        }
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    [Authorize(Policy = Policies.MustBeAdmin)]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            bool result = this.todoTaskTagDatabaseService.DeleteById(id);
            await this.todoTaskTagDatabaseService.SaveAsync();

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
                "An error occured while deleting a todo task tag!"));
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    [Authorize(Policy = Policies.MustBeAdmin)]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTaskTagModel todoTaskTag)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTag = await this.todoTaskTagDatabaseService.GetByTagNameAsync(todoTaskTag.TagName);
            if (foundTag != null)
            {
                this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
                return this.BadRequest($"Tag already exists with such name - '{todoTaskTag.TagName}'.");
            }

            bool result = this.todoTaskTagDatabaseService.Update(new TodoTaskTag()
            {
                Id = id,
                TagName = todoTaskTag.TagName,
            });

            await this.todoTaskTagDatabaseService.SaveAsync();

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
                "An error occured while updating a todo task tag!"));
        }
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskTagModel>> GetById(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        var foundTodoTaskTag = await this.todoTaskTagDatabaseService.GetByIdAsync(id);

        if (foundTodoTaskTag == null)
        {
            return this.NotFound($"Todo task tag by id '{id}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoTaskTag.MapToTodoTaskTagModel());
    }

    [HttpGet("byname/{tagName}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoTaskTagModel>> GetByName(string tagName)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        var foundTodoTaskTag = await this.todoTaskTagDatabaseService.GetByTagNameAsync(tagName);

        if (foundTodoTaskTag == null)
        {
            return this.NotFound($"Todo task tag by name '{tagName}' not found.");
        }

        this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);
        return this.Ok(foundTodoTaskTag.MapToTodoTaskTagModel());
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

                var pagedTodoTaskTags = await this.todoTaskTagDatabaseService.GetAtPageAsync(page.Value, pageLength.Value);

                return this.Ok(pagedTodoTaskTags.MapTo(t => t.MapToTodoTaskTagModel()));
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            var todoTaskTags = await this.todoTaskTagDatabaseService.GetAllAsync();

            return this.Ok(todoTaskTags.Select(t => t.MapToTodoTaskTagModel()));

        }
        catch (ArgumentException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status400BadRequest,
                "Provided invalid page details!"));
        }
    }

    [HttpPost("/api/todotasks/{taskId:long}/todotasktags")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> AddNewTagToTodoTask(long taskId, [FromBody] TodoTaskTagModel todoTaskTag)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(taskId);

            if (foundTodoTask == null)
            {
                return this.NotFound($"Task by id '{taskId}' not found.");
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                return this.Forbid();
            }

            var result = await this.todoTaskTagDatabaseService.AddNewTagToTodoTaskAsync(todoTaskTag.MaptToTodoTaskTag(), taskId);
            if (result == ModifyTodoTaskTagsResult.TaskNotFound)
            {
                return this.NotFound($"Task by id '{taskId}' not found.");
            }

            await this.todoTaskTagDatabaseService.SaveAsync();
            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a todo task tag to a task!"));
        }
    }

    [HttpPost("/api/todotasks/{taskId:long}/todotasktags/{tagId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> AddExistingTagToTodoTask(long taskId, long tagId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(taskId);

            if (foundTodoTask == null)
            {
                return this.NotFound($"Task by id '{taskId}' not found.");
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                return this.Forbid();
            }

            var result = await this.todoTaskTagDatabaseService.AddExistingTagToTodoTaskAsync(tagId, taskId);
            if (result == ModifyTodoTaskTagsResult.TaskNotFound)
            {
                return this.NotFound($"Task by id '{taskId}' not found.");
            }

            if (result == ModifyTodoTaskTagsResult.TagNotFound)
            {
                return this.NotFound($"Tag by id '{tagId}' not found.");
            }

            await this.todoTaskTagDatabaseService.SaveAsync();
            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a todo task tag to a task!"));
        }
    }

    [HttpDelete("/api/todotasks/{taskId:long}/todotasktags/{tagId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize]
    public async Task<IActionResult> RemoveTagFromTodoTask(long taskId, long tagId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoTask = await this.todoTaskDatabaseService.GetByIdWithTodoListAsync(taskId);

            if (foundTodoTask == null)
            {
                return this.NotFound($"Task by id '{taskId}' not found.");
            }

            if (!await this.authorizationService.IsAuthorizedAnyForResource(
                this.HttpContext,
                foundTodoTask,
                Policies.MustBeEditorOfTodoTask,
                Policies.MustBeOwnerOfTodoTask))
            {
                return this.Forbid();
            }

            var result = await this.todoTaskTagDatabaseService.RemoveTagFromTodoTaskAsync(tagId, taskId);
            if (result == ModifyTodoTaskTagsResult.TaskNotFound)
            {
                return this.NotFound($"Task by id '{taskId}' not found.");
            }

            if (result == ModifyTodoTaskTagsResult.TagNotFound)
            {
                return this.NotFound($"Tag by id '{tagId}' not found.");
            }

            await this.todoTaskTagDatabaseService.SaveAsync();
            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.NoContent();
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a todo task tag to a task!"));
        }
    }

    [HttpGet("/api/todotasks/{taskId:long}/todotasktags")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllTagsOfTodoTask(long taskId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoTaskTags = await this.todoTaskTagDatabaseService.GetAssignedTagsForTaskAsync(taskId);

            if (foundTodoTaskTags == null)
            {
                return this.NotFound($"Todo task tag id '{taskId}' not found.");
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.Ok(foundTodoTaskTags.Select(t => t.MapToTodoTaskTagModel()));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a todo task tag to a task!"));
        }
    }

    [HttpGet("/api/todotasks/{taskId:long}/todotasktags/unassigned")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllUnassignedTagsOFTodoTask(long taskId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState.Values.SelectMany(model => model.Errors)
                .Select(e => e.ErrorMessage));
        }

        try
        {
            var foundTodoTaskTags = await this.todoTaskTagDatabaseService.GetUnassignedTagsForTaskAsync(taskId);

            if (foundTodoTaskTags == null)
            {
                return this.NotFound($"Todo task tag id '{taskId}' not found.");
            }

            this.logger.LogInformation("Request handled successfully at '{Route}'.", this.Request.Path.Value);

            return this.Ok(foundTodoTaskTags.Select(t => t.MapToTodoTaskTagModel()));
        }
        catch (DbUpdateException ex)
        {
            this.logger.LogError(ex.Message);
            return await Task.FromResult(this.StatusCode(StatusCodes.Status500InternalServerError,
                "An error occured while adding a todo task tag to a task!"));
        }
    }
}
