using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Enums;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;

namespace TodoListApp.WebApi.Services;
public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly TodoListDbContext dbContext;

    public TodoTaskDatabaseService(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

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

        newEntity.Tags = new List<TodoTaskTagEntity>();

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

    public async Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, string status, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FirstOrDefaultAsync(t => t.AssigneeId == assigneeId && t.Id == taskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        // formating status name
        status = status.Trim();

        var foundStatus = await this.dbContext.TodoTasksStatuses.
            FirstOrDefaultAsync(s => s.StatusName == status, token ?? CancellationToken.None);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    public async Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, long statusId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.
            FirstOrDefaultAsync(t => t.AssigneeId == assigneeId && t.Id == taskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        var foundStatus = await this.dbContext.TodoTasksStatuses.FindAsync(statusId, token ?? CancellationToken.None);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    public async Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, string status, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FindAsync(taskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        // formating status name
        status = status.Trim();

        var foundStatus = await this.dbContext.TodoTasksStatuses.
            FirstOrDefaultAsync(s => s.StatusName == status, token ?? CancellationToken.None);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

    public async Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, long statusId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FindAsync(taskId, token ?? CancellationToken.None);

        if (foundTodoTask == null)
        {
            return ChangeTaskStatusResult.TaskNotFound;
        }

        var foundStatus = await this.dbContext.TodoTasksStatuses.FindAsync(statusId, token ?? CancellationToken.None);

        if (foundStatus == null)
        {
            return ChangeTaskStatusResult.StatusNotFound;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return ChangeTaskStatusResult.Success;
    }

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

    public async Task<IEnumerable<TodoTask>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Include(t => t.Tags).
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
    }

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

    public async Task<TodoTask?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        var todoTaskEntity = await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Include(t => t.Tags).
            FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None);

        return todoTaskEntity?.MapToTodoTask();
    }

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

    public void Save()
    {
        _ = this.dbContext.SaveChanges();
    }

    public async Task SaveAsync(CancellationToken? token = null)
    {
        _ = await this.dbContext.SaveChangesAsync();
    }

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
