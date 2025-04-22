using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Enums;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services;

/// <summary>
/// Service for managing TodoTask entities in the database.
/// Provides CRUD operations for TodoTask and related business logic.
/// </summary>
public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly TodoListDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskDatabaseService"/> class.
    /// </summary>
    /// <param name="dbContext">The <see cref="TodoListDbContext"/> used to interact with the database.</param>
    public TodoTaskDatabaseService(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>
    /// Adds a new TodoTask entity to the database synchronously.
    /// This method also associates tags with the task if provided,
    /// checking for existing tags before adding them.
    /// </summary>
    /// <param name="entity">The <see cref="TodoTask"/> entity to add.</param>
    /// <exception cref="ArgumentNullException">Thrown if the entity is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the provided TaskStatus ID does not exist.</exception>
    public void Add(TodoTask entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (!this.dbContext.TodoTasksStatuses.Any(s => s.Id == entity.StatusId))
        {
            throw new InvalidOperationException("TaskStatus ID does not exists.");
        }

        var newEntity = entity.MapToTodoTaskEntityNoTags();
        _ = this.dbContext.Add(newEntity);
        if (entity.Tags == null || entity.Tags.Count == 0)
        {
            return;
        }

        var existingTags = this.dbContext.TodoTaskTags.
            Where(t => entity.Tags.Select(tag => tag.TagName).Contains(t.TagName)).
            ToList();

        var existingTagsNameHashSet = new HashSet<string>(existingTags.Select(t => t.TagName));

        foreach (var tag in existingTags)
        {
            newEntity.Tags.Add(tag);
        }

        foreach (var tag in entity.Tags.Where(t => !existingTagsNameHashSet.Contains(t.TagName)))
        {
            newEntity.Tags.Add(new TodoTaskTagEntity()
            {
                TagName = tag.TagName,
            });
        }
    }

    /// <summary>
    /// Adds a new TodoTask entity to the database asynchronously.
    /// This method also associates tags with the task if provided,
    /// checking for existing tags before adding them.
    /// </summary>
    /// <param name="entity">The <see cref="TodoTask"/> entity to add.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the entity is null.</exception>
    /// <exception cref="ArgumentException">Thrown if the provided TaskStatus ID does not exist.</exception>
    public async Task AddAsync(TodoTask entity, CancellationToken? token = null)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (!await this.dbContext.TodoTasksStatuses.AnyAsync(s => s.Id == entity.StatusId, token ?? CancellationToken.None))
        {
            throw new ArgumentException("TaskStatus ID does not exist.", nameof(entity));
        }

        var newEntity = entity.MapToTodoTaskEntityNoTags();
        _ = await this.dbContext.AddAsync(newEntity, token ?? CancellationToken.None);
        if (entity.Tags == null || entity.Tags.Count == 0)
        {
            return;
        }

        var existingTags = await this.dbContext.TodoTaskTags.
            Where(t => entity.Tags.Select(tag => tag.TagName).Contains(t.TagName)).
            ToListAsync(token ?? CancellationToken.None);

        var existingTagsNameHashSet = new HashSet<string>(existingTags.Select(t => t.TagName));

        foreach (var tag in existingTags)
        {
            newEntity.Tags.Add(tag);
        }

        foreach (var tag in entity.Tags.Where(t => !existingTagsNameHashSet.Contains(t.TagName)))
        {
            newEntity.Tags.Add(new TodoTaskTagEntity()
            {
                TagName = tag.TagName,
            });
        }
    }

    /// <summary>
    /// Changes the status of a task assigned to a user by assignee ID and task ID, using the status name.
    /// </summary>
    /// <param name="assigneeId">The ID of the user assigned to the task.</param>
    /// <param name="taskId">The ID of the task to update.</param>
    /// <param name="status">The new status name of the task.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="ChangeTaskStatusResult"/> indicating the result of the operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the status is null or empty.</exception>
    public async Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, string status, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FirstOrDefaultAsync(t => t.AssigneeId == assigneeId && t.Id == taskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        // formating status name
        status = status?.Trim() ?? string.Empty;

        var foundStatus = await this.dbContext.TodoTasksStatuses.
            FirstOrDefaultAsync(s => s.StatusName == status, token ?? CancellationToken.None);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    /// <summary>
    /// Changes the status of a task assigned to a user by assignee ID and task ID, using the status ID.
    /// </summary>
    /// <param name="assigneeId">The ID of the user assigned to the task.</param>
    /// <param name="taskId">The ID of the task to update.</param>
    /// <param name="statusId">The ID of the new status to assign to the task.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="ChangeTaskStatusResult"/> indicating the result of the operation.</returns>
    public async Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, long statusId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.
            FirstOrDefaultAsync(t => t.AssigneeId == assigneeId && t.Id == taskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        var foundStatus = await this.dbContext.TodoTasksStatuses.FindAsync(statusId);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    /// <summary>
    /// Changes the status of a task by task ID, using the status name.
    /// </summary>
    /// <param name="taskId">The ID of the task to update.</param>
    /// <param name="status">The new status name of the task.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="ChangeTaskStatusResult"/> indicating the result of the operation.</returns>
    public async Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, string status, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FindAsync(taskId);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        // formating status name
        status = status?.Trim() ?? string.Empty;

        var foundStatus = await this.dbContext.TodoTasksStatuses.
            FirstOrDefaultAsync(s => s.StatusName == status, token ?? CancellationToken.None);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    /// <summary>
    /// Changes the status of a task by task ID, using the status ID.
    /// </summary>
    /// <param name="taskId">The ID of the task to update.</param>
    /// <param name="statusId">The ID of the new status to assign to the task.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="ChangeTaskStatusResult"/> indicating the result of the operation.</returns>
    public async Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, long statusId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FindAsync(taskId);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        var foundStatus = await this.dbContext.TodoTasksStatuses.FindAsync(statusId);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    /// <summary>
    /// Deletes a task by its ID.
    /// </summary>
    /// <param name="id">The ID of the task to delete.</param>
    /// <returns>True if the task was found and deleted; otherwise, false.</returns>
    public bool DeleteById(long id)
    {
        var foundTask = this.dbContext.TodoTasks.Find(id);

        if (foundTask != null)
        {
            _ = this.dbContext.TodoTasks.Remove(foundTask);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Retrieves all tasks assigned to a user.
    /// </summary>
    /// <param name="assigneeId">The ID of the user assigned to the tasks.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A list of <see cref="TodoTask"/> assigned to the specified user.</returns>
    public async Task<IEnumerable<TodoTask>> GetAllAssignedTasksAsync(long assigneeId, CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasks
            .AsNoTracking()
            .Include(t => t.Status)
            .Include(t => t.Tags)
            .Where(t => t.AssigneeId == assigneeId)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves all tasks assigned to a user with pagination.
    /// </summary>
    /// <param name="assigneeId">The ID of the user assigned to the tasks.</param>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of tasks per page.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="PagingInfo{TodoTask}"/> containing the paged list of tasks assigned to the specified user.</returns>
    public async Task<PagingInfo<TodoTask>> GetAllAssignedTasksPaginatedAsync(long assigneeId, int page, int pageLength, CancellationToken? token = null)
    {
        var query = this.dbContext.TodoTasks.AsNoTracking()
            .Include(t => t.Status)
            .Include(t => t.Tags)
            .Where(t => t.AssigneeId == assigneeId);

        var totalCount = await query.CountAsync(token ?? CancellationToken.None);

        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves all tasks from the database.
    /// </summary>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A collection of all <see cref="TodoTask"/> objects.</returns>
    public async Task<IEnumerable<TodoTask>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Include(t => t.Tags).
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves all assigned tasks with filtering and pagination support.
    /// </summary>
    /// <param name="assigneeId">The ID of the assignee for the tasks.</param>
    /// <param name="todoTaskFilter">An optional filter to apply to the tasks.</param>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of tasks per page.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="PagingInfo{TodoTask}"/> containing the paged list of tasks assigned to the specified user.</returns>
    public async Task<PagingInfo<TodoTask>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null)
    {
        var query = this.dbContext.TodoTasks.
            Include(t => t.Status).
            Include(t => t.Tags).
            AsNoTracking().
            Where(t => t.AssigneeId == assigneeId);

        if (todoTaskFilter != null)
        {
            query = FilterTodoTasks(query, todoTaskFilter);

            switch (todoTaskFilter.OrderBy)
            {
                case TodoTaskFilterOrderBy.Status:
                    query = todoTaskFilter.SortDirection == SortDirection.Descending ?
                        query.OrderByDescending(t => t.Status.StatusName) :
                        query.OrderBy(t => t.Status.StatusName);
                    break;
                case TodoTaskFilterOrderBy.CreatedDate:
                    query = todoTaskFilter.SortDirection == SortDirection.Descending ?
                        query.OrderByDescending(t => t.CreatedDate) :
                        query.OrderBy(t => t.CreatedDate);
                    break;
                case TodoTaskFilterOrderBy.DueDate:
                    query = todoTaskFilter.SortDirection == SortDirection.Descending ?
                        query.OrderByDescending(t => t.TaskDueDate) :
                        query.OrderBy(t => t.TaskDueDate);
                    break;
                default:
                    break;
            }
        }

        var totalCount = await query.CountAsync(token ?? CancellationToken.None);
        var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves all tasks for a specified to-do list.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list to retrieve tasks for.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A collection of tasks for the specified to-do list, or null if the to-do list was not found.</returns>
    public async Task<IEnumerable<TodoTask>?> GetAllTasksForTodoList(long todoListId, CancellationToken? token = null)
    {
        var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

        if (foundTodoList == null)
        {
            return null;
        }

        return await this.dbContext.TodoTasks
            .Include(t => t.Status)
            .Include(t => t.Tags)
            .AsNoTracking()
            .Where(t => t.TodoListId == todoListId)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves all tasks for a specified to-do list asynchronously.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list to retrieve tasks for.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A collection of tasks for the specified to-do list, or null if the to-do list was not found.</returns>
    public async Task<IEnumerable<TodoTask>?> GetAllTasksForTodoListAsync(long todoListId, CancellationToken? token = null)
    {
        var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

        if (foundTodoList == null)
        {
            return null;
        }

        return await this.dbContext.TodoTasks
            .AsNoTracking()
            .Include(t => t.Status)
            .Include(t => t.Tags)
            .Where(t => t.TodoListId == todoListId)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves all tasks for a specified to-do list with pagination support.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list to retrieve tasks for.</param>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of tasks per page.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="PagingInfo{TodoTask}"/> object containing the paged tasks for the specified to-do list, or null if the to-do list was not found.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to zero.</exception>
    public async Task<PagingInfo<TodoTask>?> GetAllTasksForTodoListPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        if (pageLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

        if (foundTodoList == null)
        {
            return null;
        }

        var query = this.dbContext.TodoTasks
            .AsNoTracking()
            .Include(t => t.Status)
            .Include(t => t.Tags)
            .Where(t => t.TodoListId == todoListId);

        var totalCount = await query.CountAsync(token ?? CancellationToken.None);

        var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves tasks with pagination support.
    /// </summary>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of tasks per page.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A <see cref="PagingInfo{TodoTask}"/> object containing the paged list of tasks.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to zero.</exception>
    public async Task<PagingInfo<TodoTask>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        if (pageLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        var query = this.dbContext.TodoTasks.AsNoTracking().Include(t => t.Status).Include(t => t.Tags);
        var totalCount = await query.CountAsync(token ?? CancellationToken.None);
        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength).Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves a task by its ID.
    /// </summary>
    /// <param name="id">The ID of the task to retrieve.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>The task with the specified ID, or null if not found.</returns>
    public async Task<TodoTask?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        var todoTaskEntity = await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None);

        return todoTaskEntity?.MapToTodoTask();
    }

    /// <summary>
    /// Retrieves a task by its ID, including the associated to-do list.
    /// </summary>
    /// <param name="id">The ID of the task to retrieve.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>The task with the specified ID, including the to-do list, or null if not found.</returns>
    public async Task<TodoTask?> GetByIdWithTodoListAsync(long id, CancellationToken? token = null)
    {
        var todoTaskEntity = await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Include(t => t.Tags).
            Include(t => t.TodoList).
            FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None);

        if (todoTaskEntity == null)
        {
            return null;
        }

        return todoTaskEntity.MapToTodoTaskWithList();
    }

    /// <summary>
    /// Saves the changes to the database synchronously.
    /// </summary>
    /// <remarks>
    /// This method commits the changes made to the `dbContext` to the database.
    /// </remarks>
    public void Save()
    {
        _ = this.dbContext.SaveChanges();
    }

    /// <summary>
    /// Saves the changes to the database asynchronously.
    /// </summary>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A task representing the asynchronous save operation.</returns>
    public async Task SaveAsync(CancellationToken? token = null)
    {
        _ = await this.dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Updates an existing TodoTask entity in the database.
    /// </summary>
    /// <param name="entity">The TodoTask entity to update.</param>
    /// <returns>True if the task was successfully found and updated; otherwise, false.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the TaskStatus ID does not exist in the database.</exception>
    public bool Update(TodoTask entity)
    {
        var foundTask = this.dbContext.TodoTasks.
            Include(t => t.Status).
            Include(t => t.Tags).
            FirstOrDefault(t => t.Id == entity.Id);

        if (foundTask == null)
        {
            return false;
        }

        if (!this.dbContext.TodoTasksStatuses.Any(s => s.Id == entity.StatusId))
        {
            throw new InvalidOperationException("TaskStatus ID does not exists.");
        }

        entity.MapToExistingTodoTaskEntity(foundTask);
        return true;
    }

    /// <summary>
    /// Retrieves all tasks assigned to a specific assignee with optional filtering and sorting.
    /// </summary>
    /// <param name="assigneeId">The ID of the assignee for whom tasks are being retrieved.</param>
    /// <param name="todoTaskFilter">Optional filter criteria to apply on the tasks.</param>
    /// <param name="token">The cancellation token for the asynchronous operation.</param>
    /// <returns>A list of TodoTask entities that match the specified assignee and filter criteria.</returns>
    public async Task<IEnumerable<TodoTask>> GetAllFilteredAssignedTasksAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, CancellationToken? token = null)
    {
        var query = this.dbContext.TodoTasks.
            Include(t => t.Status).
            Include(t => t.Tags).
            AsNoTracking().
            Where(t => t.AssigneeId == assigneeId);

        if (todoTaskFilter != null)
        {
            query = FilterTodoTasks(query, todoTaskFilter);

            switch (todoTaskFilter.OrderBy)
            {
                case TodoTaskFilterOrderBy.Status:
                    query = todoTaskFilter.SortDirection == SortDirection.Descending ?
                        query.OrderByDescending(t => t.Status.StatusName) :
                        query.OrderBy(t => t.Status.StatusName);
                    break;
                case TodoTaskFilterOrderBy.CreatedDate:
                    query = todoTaskFilter.SortDirection == SortDirection.Descending ?
                        query.OrderByDescending(t => t.CreatedDate) :
                        query.OrderBy(t => t.CreatedDate);
                    break;
                case TodoTaskFilterOrderBy.DueDate:
                    query = todoTaskFilter.SortDirection == SortDirection.Descending ?
                        query.OrderByDescending(t => t.TaskDueDate) :
                        query.OrderBy(t => t.TaskDueDate);
                    break;
                default:
                    break;
            }
        }

        return await query.Select(t => t.MapToTodoTask()).ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves all TodoTasks that contain a specific title.
    /// </summary>
    /// <param name="title">The title (or part of the title) to search for in the TodoTasks.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A list of TodoTasks matching the specified title.</returns>
    public async Task<IEnumerable<TodoTask>> GetAllTodoTasksByTitleAsync(string title, CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Include(t => t.Tags).
            Where(t => t.Title.Contains(title)).
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves a paginated list of TodoTasks that contain a specific title.
    /// </summary>
    /// <param name="title">The title (or part of the title) to search for in the TodoTasks.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A paginated list of TodoTasks matching the specified title.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when page or pageLength is less than or equal to zero.</exception>
    public async Task<PagingInfo<TodoTask>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength, CancellationToken? token = null)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        if (pageLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        var query = this.dbContext.TodoTasks.AsNoTracking().Include(t => t.Status).Include(t => t.Tags).Where(t => t.Title.Contains(title));
        var totalCount = await query.CountAsync(token ?? CancellationToken.None);
        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength).Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves all TodoTasks that are associated with a specific tag.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the tag to filter the TodoTasks by.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A list of TodoTasks associated with the specified tag, or null if the tag is not found.</returns>
    public async Task<IEnumerable<TodoTask>?> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null)
    {
        var foundTag = await this.dbContext.TodoTaskTags.
            FirstOrDefaultAsync(t => t.Id == todoTaskTagId);

        if (foundTag == null)
        {
            return null;
        }

        return await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Tags).
            Include(t => t.Status).
            Where(t => t.Tags.Any(tag => tag.Id == foundTag.Id)).
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves a paginated list of TodoTasks that are associated with a specific tag.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the tag to filter the TodoTasks by.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A paginated list of TodoTasks associated with the specified tag, or null if the tag is not found.</returns>
    public async Task<PagingInfo<TodoTask>?> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null)
    {
        var foundTag = await this.dbContext.TodoTaskTags.
            FirstOrDefaultAsync(t => t.Id == todoTaskTagId);

        if (foundTag == null)
        {
            return null;
        }

        var query = this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Tags).
            Include(t => t.Status).
            Where(t => t.Tags.Any(tag => tag.Id == foundTag.Id));

        var totalCount = await query.CountAsync(token ?? CancellationToken.None);

        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength).Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves all TodoTasks that are associated with a specific tag name.
    /// </summary>
    /// <param name="todoTaskTagName">The name of the tag to filter the TodoTasks by.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A list of TodoTasks associated with the specified tag name, or null if the tag is not found.</returns>
    public async Task<IEnumerable<TodoTask>?> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null)
    {
        var foundTag = await this.dbContext.TodoTaskTags.
            FirstOrDefaultAsync(t => t.TagName == todoTaskTagName);

        if (foundTag == null)
        {
            return null;
        }

        return await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Tags).
            Include(t => t.Status).
            Where(t => t.Tags.Any(tag => tag.Id == foundTag.Id)).
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves a paginated list of TodoTasks that are associated with a specific tag name.
    /// </summary>
    /// <param name="todoTaskTagName">The name of the tag to filter the TodoTasks by.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A paginated list of TodoTasks associated with the specified tag name, or null if the tag is not found.</returns>
    public async Task<PagingInfo<TodoTask>?> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null)
    {
        var foundTag = await this.dbContext.TodoTaskTags.
            FirstOrDefaultAsync(t => t.TagName == todoTaskTagName);

        if (foundTag == null)
        {
            return null;
        }

        var query = this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Tags).
            Include(t => t.Status).
            Where(t => t.Tags.Any(tag => tag.Id == foundTag.Id));

        var totalCount = await query.CountAsync(token ?? CancellationToken.None);

        var pagedItems = await query.Skip((page - 1) * pageLength)
            .Take(pageLength).Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);

    }

    private static IQueryable<TodoTaskEntity> FilterTodoTasks(IQueryable<TodoTaskEntity> query, TodoTaskFilter todoTaskFilter)
    {
        ArgumentNullException.ThrowIfNull(todoTaskFilter);

        if (!string.IsNullOrEmpty(todoTaskFilter.Status))
        {
            query = query.Where(t => t.Status.StatusName == todoTaskFilter.Status);
        }

        if (todoTaskFilter.MinCreateDate.HasValue)
        {
            query = query.Where(t => t.CreatedDate >= todoTaskFilter.MinCreateDate);
        }

        if (todoTaskFilter.MaxCreateDate.HasValue)
        {
            query = query.Where(t => t.CreatedDate <= todoTaskFilter.MaxCreateDate);
        }

        if (todoTaskFilter.MinDueDate.HasValue)
        {
            query = query.Where(t => t.TaskDueDate >= todoTaskFilter.MinDueDate);
        }

        if (todoTaskFilter.MaxDueDate.HasValue)
        {
            query = query.Where(t => t.TaskDueDate <= todoTaskFilter.MaxDueDate);
        }

        return query;
    }
}
