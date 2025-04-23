using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services;

/// <summary>
/// Service for managing TodoTaskTag entities in the database.
/// Provides CRUD operations for TodoTask and related business logic.
/// </summary>
public class TodoTaskTagDatabaseService : ITodoTaskTagDatabaseService
{
    private readonly TodoListDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskTagDatabaseService"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used for interacting with the database.</param>
    /// <exception cref="ArgumentNullException">Thrown if the dbContext is null.</exception>
    public TodoTaskTagDatabaseService(TodoListDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        this.dbContext = dbContext;
    }

    /// <summary>
    /// Adds a new TodoTaskTag entity to the database.
    /// </summary>
    /// <param name="entity">The TodoTaskTag entity to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public void Add(TodoTaskTag entity)
    {
        ValidateTodoTaskTag(entity);

        var newEntity = entity.MapToTodoTaskTag();
        _ = this.dbContext.Add(newEntity);
    }

    /// <summary>
    /// Adds a new TodoTaskTag entity to the database asynchronously.
    /// </summary>
    /// <param name="entity">The TodoTaskTag entity to add.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public async Task AddAsync(TodoTaskTag entity, CancellationToken? token = null)
    {
        ValidateTodoTaskTag(entity);

        var newEntity = entity.MapToTodoTaskTag();
        _ = await this.dbContext.AddAsync(newEntity, token ?? CancellationToken.None);
    }

    /// <summary>
    /// Adds an existing tag to a TodoTask by its ID.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the tag to add.</param>
    /// <param name="todoTaskId">The ID of the TodoTask to which the tag will be added.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, with a result indicating success or failure.</returns>
    public async Task<ModifyTodoTaskTagsResult> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == todoTaskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ModifyTodoTaskTagsResult.TaskNotFound;
        }

        var foundTag = await this.dbContext.TodoTaskTags.FindAsync(todoTaskTagId);

        if (foundTag == null)
        {
            return ModifyTodoTaskTagsResult.TagNotFound;
        }

        foundTodoTask.Tags.Add(foundTag);
        return ModifyTodoTaskTagsResult.Success;
    }

    /// <summary>
    /// Adds a new tag to a TodoTask. If the tag already exists, it adds the existing tag; otherwise, it creates a new tag.
    /// </summary>
    /// <param name="todoTaskTag">The TodoTaskTag to add.</param>
    /// <param name="todoTaskId">The ID of the TodoTask to which the tag will be added.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, with a result indicating success or failure.</returns>
    public async Task<ModifyTodoTaskTagsResult> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null)
    {
        ValidateTodoTaskTag(todoTaskTag);

        var foundTodoTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == todoTaskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ModifyTodoTaskTagsResult.TaskNotFound;
        }

        var foundTagByName = await this.dbContext.TodoTaskTags.FirstOrDefaultAsync(t => t.TagName == todoTaskTag.TagName, token ?? CancellationToken.None);

        if (foundTagByName != null)
        {
            foundTodoTask.Tags.Add(foundTagByName);
            return ModifyTodoTaskTagsResult.Success;
        }

        foundTodoTask.Tags.Add(new TodoTaskTagEntity()
        {
            TagName = todoTaskTag.TagName,
        });

        return ModifyTodoTaskTagsResult.Success;
    }

    /// <summary>
    /// Deletes a TodoTaskTag by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to delete.</param>
    /// <returns>True if the tag was successfully deleted; otherwise, false.</returns>
    public bool DeleteById(long id)
    {
        var foundTaskTag = this.dbContext.TodoTaskTags.Find(id);

        if (foundTaskTag != null)
        {
            _ = this.dbContext.TodoTaskTags.Remove(foundTaskTag);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Retrieves all TodoTaskTags from the database.
    /// </summary>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing a list of TodoTaskTags.</returns>
    public async Task<IEnumerable<TodoTaskTag>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTaskTags.
            AsNoTracking().
            Select(t => t.MapToTodoTaskTag()).
            ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves all tags assigned to a specific TodoTask by its ID.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask for which to retrieve the tags.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing a list of TodoTaskTags assigned to the task, or null if the task is not found.</returns>
    public async Task<IEnumerable<TodoTaskTag>?> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        var foundTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == taskId, token ?? CancellationToken.None);

        if (foundTask == null)
        {
            return null;
        }

        var tags = foundTask.Tags.Select(t => new TodoTaskTag()
        {
            Id = t.Id,
            TagName = t.TagName,
        }).ToList();

        return tags;
    }

    /// <summary>
    /// Retrieves a paginated list of TodoTaskTags.
    /// </summary>
    /// <param name="page">The page number to retrieve (starting from 1).</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing the paginated result of TodoTaskTags.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="pageLength"/> are less than or equal to zero.</exception>
    public async Task<PagingInfo<TodoTaskTag>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
    {
        ValidatePaging(page, pageLength);

        var query = this.dbContext.TodoTaskTags.AsNoTracking();
        var totalCount = await query.CountAsync(token ?? CancellationToken.None);
        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength).Select(t => t.MapToTodoTaskTag())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTaskTag>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves a TodoTaskTag by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to retrieve.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing the TodoTaskTag if found, or null if not found.</returns>
    public async Task<TodoTaskTag?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        return (await this.dbContext.TodoTaskTags.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None))?.MapToTodoTaskTag();
    }

    /// <summary>
    /// Retrieves a TodoTaskTag by its tag name.
    /// </summary>
    /// <param name="tagName">The name of the tag to retrieve.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing the TodoTaskTag if found, or null if not found.</returns>
    public async Task<TodoTaskTag?> GetByTagNameAsync(string tagName, CancellationToken? token = null)
    {
        return (await this.dbContext.TodoTaskTags.
            AsNoTracking().
            FirstOrDefaultAsync(t => t.TagName == tagName, token ?? CancellationToken.None))?.
            MapToTodoTaskTag();
    }

    /// <summary>
    /// Retrieves a list of unassigned tags for a specific TodoTask.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask for which to retrieve unassigned tags.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing a list of unassigned TodoTaskTags, or null if the task is not found.</returns>
    public async Task<IEnumerable<TodoTaskTag>?> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        var foundTask = await this.dbContext.TodoTasks.
            AsNoTracking().
            FirstOrDefaultAsync(t => t.Id == taskId, token ?? CancellationToken.None);

        if (foundTask == null)
        {
            return null;
        }

        var foundUnassignedTags = await this.dbContext.TodoTaskTags
            .Where(t => !t.Tasks.Any(task => task.Id == taskId)).Select(t => new TodoTaskTag()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToListAsync(token ?? CancellationToken.None);

        return foundUnassignedTags;
    }

    /// <summary>
    /// Removes a tag from a TodoTask by its tag ID and TodoTask ID.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the TodoTaskTag to remove.</param>
    /// <param name="todoTaskId">The ID of the TodoTask from which to remove the tag.</param>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing the result of the operation.</returns>
    public async Task<ModifyTodoTaskTagsResult> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == todoTaskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ModifyTodoTaskTagsResult.TaskNotFound;
        }

        var foundTag = await this.dbContext.TodoTaskTags.FindAsync(todoTaskTagId);

        if (foundTag == null)
        {
            return ModifyTodoTaskTagsResult.TagNotFound;
        }

        if (!foundTodoTask.Tags.Any(t => t.Id == todoTaskTagId))
        {
            return ModifyTodoTaskTagsResult.ExistingTagInTaskNotFound;
        }

        _ = foundTodoTask.Tags.Remove(foundTag);
        return ModifyTodoTaskTagsResult.Success;
    }

    /// <summary>
    /// Saves changes made to the TodoListDbContext synchronously.
    /// </summary>
    /// <remarks>
    /// This method commits any changes made to the DbContext back to the database.
    /// </remarks>
    public void Save()
    {
        _ = this.dbContext.SaveChanges();
    }

    /// <summary>
    /// Saves changes made to the TodoListDbContext asynchronously.
    /// </summary>
    /// <param name="token">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SaveAsync(CancellationToken? token = null)
    {
        _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Updates a TodoTaskTag in the database.
    /// </summary>
    /// <param name="entity">The TodoTaskTag entity to update.</param>
    /// <returns>True if the update was successful, false if the tag was not found.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public bool Update(TodoTaskTag entity)
    {
        ValidateTodoTaskTag(entity);

        var foundTaskTag = this.dbContext.TodoTaskTags.Find(entity.Id);

        if (foundTaskTag == null)
        {
            return false;
        }

        foundTaskTag.TagName = entity.TagName;
        return true;
    }

    private static void ValidateTodoTaskTag(TodoTaskTag entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
    }

    private static void ValidatePaging(int page, int pageLength)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        if (pageLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }
    }
}
