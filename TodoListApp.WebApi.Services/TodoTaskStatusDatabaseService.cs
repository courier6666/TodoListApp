using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.DatabaseAccess;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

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
        throw new NotImplementedException();
    }

    public Task AddAsync(TodoTaskStatus entity, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public bool DeleteById(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TodoTaskStatus>> GetAllAsync(CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public Task<TodoTaskStatus?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public void Save()
    {
        throw new NotImplementedException();
    }

    public Task SaveAsync(CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public bool Update(TodoTaskStatus entity)
    {
        throw new NotImplementedException();
    }
}
