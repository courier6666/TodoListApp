using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services;

/// <summary>
/// Service for managing TodoTaskStatus entities in the database.
/// Provides CRUD operations for TodoTask and related business logic.
/// </summary>
public class TodoTaskStatusDatabaseService : ITodoTaskStatusDatabaseService
{
    private readonly TodoListDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskStatusDatabaseService"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to interact with the TodoTaskStatus data.</param>
    public TodoTaskStatusDatabaseService(TodoListDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        this.dbContext = dbContext;
    }

    /// <summary>
    /// Adds a new TodoTaskStatus entity to the database.
    /// </summary>
    /// <param name="entity">The TodoTaskStatus entity to be added.</param>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public void Add(TodoTaskStatus entity)
    {
        ValidateTaskStatus(entity);

        var newStatus = new TodoTaskStatusEntity()
        {
            Id = entity.Id,
            StatusName = entity.Status,
        };

        _ = this.dbContext.Add(newStatus);
    }

    /// <summary>
    /// Asynchronously adds a new TodoTaskStatus entity to the database.
    /// </summary>
    /// <param name="entity">The TodoTaskStatus entity to be added.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public async Task AddAsync(TodoTaskStatus entity, CancellationToken? token = null)
    {
        ValidateTaskStatus(entity);

        var newStatus = new TodoTaskStatusEntity()
        {
            Id = entity.Id,
            StatusName = entity.Status,
        };

        _ = await this.dbContext.AddAsync(newStatus, token ?? CancellationToken.None);
    }

    /// <summary>
    /// Deletes a TodoTaskStatus entity by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskStatus entity to delete.</param>
    /// <returns>True if the status was found and deleted; otherwise, false.</returns>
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

    /// <summary>
    /// Retrieves all TodoTaskStatus entities from the database.
    /// </summary>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of TodoTaskStatus entities.</returns>
    public async Task<IEnumerable<TodoTaskStatus>> GetAllAsync(CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasksStatuses
            .AsNoTracking()
            .Select(s => new TodoTaskStatus() { Id = s.Id, Status = s.StatusName, })
            .ToListAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Retrieves a TodoTaskStatus entity by its ID from the database.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskStatus to retrieve.</param>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the TodoTaskStatus entity with the given ID, or null if not found.</returns>
    public async Task<TodoTaskStatus?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        return await this.dbContext.TodoTasksStatuses
            .AsNoTracking()
            .Select(s => new TodoTaskStatus() { Id = s.Id, Status = s.StatusName, })
            .FirstOrDefaultAsync(s => s.Id == id, token ?? CancellationToken.None);
    }

    /// <summary>
    /// Saves changes to the database synchronously.
    /// </summary>
    public void Save()
    {
        _ = this.dbContext.SaveChanges();
    }

    /// <summary>
    /// Saves changes to the database asynchronously.
    /// </summary>
    /// <param name="token">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous save operation.</returns>
    public async Task SaveAsync(CancellationToken? token = null)
    {
        _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
    }

    /// <summary>
    /// Updates an existing TodoTaskStatus entity in the database.
    /// </summary>
    /// <param name="entity">The TodoTaskStatus entity with updated values.</param>
    /// <returns>True if the update was successful, otherwise false if the entity was not found.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the provided entity is null.</exception>
    public bool Update(TodoTaskStatus entity)
    {
        ValidateTaskStatus(entity);

        var foundStatus = this.dbContext.TodoTasksStatuses.Find(entity.Id);
        if (foundStatus == null)
        {
            return false;
        }

        foundStatus.StatusName = entity.Status;
        return true;
    }

    private static void ValidateTaskStatus(TodoTaskStatus entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
    }
}
