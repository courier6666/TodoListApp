using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Enums;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;
using InvalidOperationException = System.InvalidOperationException;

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
        if (!this.dbContext.TodoTasksStatuses.Any(s => s.Id == entity.StatusId))
        {
            throw new InvalidOperationException("TaskStatus ID does not exists.");
        }

        var newEntity = entity.MapToTodoTaskEntity();
        this.dbContext.Add(newEntity);
    }

    public async Task AddAsync(TodoTask entity, CancellationToken? token = null)
    {
        if (!await this.dbContext.TodoTasksStatuses.AnyAsync(s => s.Id == entity.StatusId, token ?? CancellationToken.None))
        {
            throw new ArgumentException("TaskStatus ID does not exist.", nameof(entity));
        }

        var newEntity = entity.MapToTodoTaskEntity();
        await this.dbContext.AddAsync(newEntity, token ?? CancellationToken.None);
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
            this.dbContext.TodoTasks.Remove(foundTask);
            return true;
        }

        return false;
    }

    public async Task<IEnumerable<TodoTask>> GetAllAssignedTasksAsync(long assigneeId, CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasks.AsNoTracking().Include(t => t.Status).Where(t => t.AssigneeId == assigneeId)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);
    }

    public async Task<PagingInfo<TodoTask>> GetAllAssignedTasksPaginatedAsync(long assigneeId, int page, int pageLength, CancellationToken? token = null)
    {
        var query = this.dbContext.TodoTasks.AsNoTracking()
            .Include(t => t.Status)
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
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
    }

    private static Expression<Func<TodoTaskEntity, bool>> BuildTodoTaskFilterExpression(TodoTaskFilter todoTaskFilter)
    {
        ArgumentNullException.ThrowIfNull(todoTaskFilter);

        var param = Expression.Parameter(typeof(TodoTaskEntity), "task");

        Expression expression = Expression.Constant(true);

        if (!string.IsNullOrEmpty(todoTaskFilter.Status))
        {
            var statusProperty = Expression.Property(param, nameof(TodoTaskEntity.Status));

            var statusNameProperty = Expression.Property(statusProperty, nameof(TodoTaskStatusEntity.StatusName));

            var statusCondition = Expression.Equal(statusNameProperty, Expression.Constant(todoTaskFilter.Status));

            expression = Expression.AndAlso(expression, statusCondition);
        }

        if (todoTaskFilter.MinCreateDate.HasValue)
        {
            var minCreatedDateProperty = Expression.Property(param, nameof(TodoTaskEntity.CreatedDate));
            var minCreatedDateCondition = Expression.GreaterThanOrEqual(minCreatedDateProperty, Expression.Constant(todoTaskFilter.MinCreateDate));

            expression = Expression.AndAlso(expression, minCreatedDateCondition);
        }

        if (todoTaskFilter.MaxCreateDate.HasValue)
        {
            var maxCreatedDateProperty = Expression.Property(param, nameof(TodoTaskEntity.CreatedDate));
            var maxCreatedDateCondition = Expression.LessThanOrEqual(maxCreatedDateProperty, Expression.Constant(todoTaskFilter.MinCreateDate));

            expression = Expression.AndAlso(expression, maxCreatedDateCondition);
        }

        if (todoTaskFilter.MinDueDate.HasValue)
        {
            var minDueDateProperty = Expression.Property(param, nameof(TodoTaskEntity.TaskDueDate));
            var minDueDateCondition = Expression.GreaterThanOrEqual(minDueDateProperty, Expression.Constant(todoTaskFilter.MinDueDate));

            expression = Expression.AndAlso(expression, minDueDateCondition);
        }

        if (todoTaskFilter.MaxDueDate.HasValue)
        {
            var maxDueDateProperty = Expression.Property(param, nameof(TodoTaskEntity.TaskDueDate));
            var maxDueDateCondition = Expression.LessThanOrEqual(maxDueDateProperty, Expression.Constant(todoTaskFilter.MinDueDate));

            expression = Expression.AndAlso(expression, maxDueDateCondition);
        }

        return Expression.Lambda<Func<TodoTaskEntity, bool>>(expression, param);
    }

    public async Task<PagingInfo<TodoTask>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null)
    {
        var query = this.dbContext.TodoTasks.
            Include(t => t.Status).
            AsNoTracking().
            Where(t => t.AssigneeId == assigneeId);

        if (todoTaskFilter != null)
        {

            var filterExpression = BuildTodoTaskFilterExpression(todoTaskFilter);

            query = query.Where(filterExpression);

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
            .AsNoTracking()
            .Where(t => t.TodoListId == todoListId)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);
    }

    public Task<IEnumerable<TodoTask>?> GetAllTasksForTodoListAsync(long todoListId, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public async Task<PagingInfo<TodoTask>?> GetAllTasksForTodoListPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

        var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

        if (foundTodoList == null)
        {
            return null;
        }

        var query = this.dbContext.TodoTasks.AsNoTracking().Include(t => t.Status)
            .Where(t => t.TodoListId == todoListId);

        var totalCount = await query.CountAsync(token ?? CancellationToken.None);

        var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);

        return new PagingInfo<TodoTask>(pagedItems, totalCount, page, pageLength);
    }

    public async Task<PagingInfo<TodoTask>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

        var query = this.dbContext.TodoTasks.AsNoTracking().Include(t => t.Status);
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
            FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None);

        return todoTaskEntity?.MapToTodoTask();
    }

    public void Save()
    {
        this.dbContext.SaveChanges();
    }

    public async Task SaveAsync(CancellationToken? token = null)
    {
        await this.dbContext.SaveChangesAsync();
    }

    public bool Update(TodoTask entity)
    {
        var foundTask = this.dbContext.TodoTasks.
            Include(t => t.Status).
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
            AsNoTracking().
            Where(t => t.AssigneeId == assigneeId);

        if (todoTaskFilter != null)
        {
            var filterExpression = BuildTodoTaskFilterExpression(todoTaskFilter);

            query = query.Where(filterExpression);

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
}
