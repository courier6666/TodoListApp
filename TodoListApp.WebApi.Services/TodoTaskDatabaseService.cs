using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Models;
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
        if (!await this.dbContext.TodoTasksStatuses.AnyAsync(s => s.Id == entity.StatusId))
        {
            throw new ArgumentException("TaskStatus ID does not exist.", nameof(entity));
        }

        var newEntity = entity.MapToTodoTaskEntity();
        await this.dbContext.AddAsync(newEntity);
    }

    public async Task<bool> ChangeTaskStatusAsync(long taskId, string status, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FindAsync(taskId);

        if (foundTodoTask == null)
        {
            return false;
        }

        //formating status name
        status = status.Trim();

        var foundStatus = await this.dbContext.TodoTasksStatuses.
            FirstOrDefaultAsync(s => s.StatusName == status);

        if (foundStatus == null)
        {
            return false;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return true;
    }

    public async Task<bool> ChangeTaskStatusAsync(long taskId, long statusId, CancellationToken? token = null)
    {
        var foundTodoTask = await this.dbContext.TodoTasks.FindAsync(taskId);

        if (foundTodoTask == null)
        {
            return false;
        }

        var foundStatus = await this.dbContext.TodoTasksStatuses.FindAsync(statusId);

        if (foundStatus == null)
        {
            return false;
        }

        foundTodoTask.StatusId = foundStatus.Id;

        return true;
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

    public async Task<IEnumerable<TodoTask>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasks.
            AsNoTracking().
            Include(t => t.Status).
            Select(t => t.MapToTodoTask()).
            ToListAsync(token ?? CancellationToken.None);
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
            .OrderBy(t => t.TaskDueDate)
            .Select(t => t.MapToTodoTask())
            .ToListAsync(token ?? CancellationToken.None);
    }

    public async Task<PagingInfo<TodoTask>?> GetAllTasksForTodoListPaginated(long todoListId, int page, int pageLength, CancellationToken? token = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

        var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

        if (foundTodoList == null)
        {
            return null;
        }

        return new PagingInfo<TodoTask>()
        {
            Items = await this.dbContext.TodoTasks.
                AsNoTracking().
                Include(t => t.Status).
                Where(t => t.TodoListId == todoListId).
                OrderBy(t => t.TaskDueDate).
                Skip((page - 1) * pageLength).
                Take(pageLength).
                Select(t => t.MapToTodoTask()).
                ToListAsync(token ?? CancellationToken.None),
            Page = page,
            PageLength = pageLength,
            TotalCount = this.dbContext.TodoLists.Count(),
        };
    }

    public async Task<PagingInfo<TodoTask>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

        return new PagingInfo<TodoTask>()
        {
            Items = await this.dbContext.TodoTasks.
                AsNoTracking().
                Include(t => t.Status).
                OrderBy(t => t.CreatedDate).
                Skip((page - 1) * pageLength).
                Take(pageLength).
                Select(t => t.MapToTodoTask()).
                ToListAsync(token ?? CancellationToken.None),
            Page = page,
            PageLength = pageLength,
            TotalCount = this.dbContext.TodoLists.Count(),
        };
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
}
