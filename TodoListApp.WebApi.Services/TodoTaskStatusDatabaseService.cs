using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services;
public class TodoTaskStatusDatabaseService : ITodoTaskStatusDatabaseService
{
    private readonly TodoListDbContext dbContext;

    public TodoTaskStatusDatabaseService(TodoListDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        this.dbContext = dbContext;
    }

    public void Add(TodoTaskStatus entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var newStatus = new TodoTaskStatusEntity()
        {
            Id = entity.Id,
            StatusName = entity.Status,
        };

        _ = this.dbContext.Add(newStatus);
    }

    public async Task AddAsync(TodoTaskStatus entity, CancellationToken? token = null)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var newStatus = new TodoTaskStatusEntity()
        {
            Id = entity.Id,
            StatusName = entity.Status,
        };

        _ = await this.dbContext.AddAsync(newStatus, token ?? CancellationToken.None);
    }

    public bool DeleteById(long id)
    {
        var foundStatus = this.dbContext.TodoTasksStatuses.Find(id);
        if (foundStatus == null)
        {
            return false;
        }

        _ = this.dbContext.TodoTasksStatuses.Remove(foundStatus);
        return true;
    }

    public async Task<IEnumerable<TodoTaskStatus>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasksStatuses
            .AsNoTracking()
            .Select(s => new TodoTaskStatus() { Id = s.Id, Status = s.StatusName, })
            .ToListAsync(token ?? CancellationToken.None);
    }

    public async Task<TodoTaskStatus?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasksStatuses
            .AsNoTracking()
            .Select(s => new TodoTaskStatus() { Id = s.Id, Status = s.StatusName, })
            .FirstOrDefaultAsync(s => s.Id == id, token ?? CancellationToken.None);
    }

    public void Save()
    {
        _ = this.dbContext.SaveChanges();
    }

    public async Task SaveAsync(CancellationToken? token = null)
    {
        _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
    }

    public bool Update(TodoTaskStatus entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var foundStatus = this.dbContext.TodoTasksStatuses.Find(entity.Id);
        if (foundStatus == null)
        {
            return false;
        }

        foundStatus.StatusName = entity.Status;
        return true;
    }
}
