using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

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
        
    }

    public Task AddAsync(TodoTask entity, CancellationToken? token = null)
    {
        throw new NotImplementedException();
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
            Include(t => t.Status).
            Select(t => new TodoTask()
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                AssigneeId = t.AssigneeId,
                CreatedDate = t.CreatedDate,
                TaskDueDate = t.TaskDueDate,
                StatusId = t.StatusId,
                TodoListId = t.TodoListId,
                Status = new TodoTaskStatus()
                {
                    Id = t.Status.Id,
                    Status = t.Status.StatusName,
                }
            }).
            ToListAsync(token ?? CancellationToken.None);
    }

    public async Task<TodoTask?> GetByIdAsync(long id, CancellationToken? token = null)
    {
        var todoTaskEntity = await this.dbContext.TodoTasks.
            Include(t => t.Status).
            FirstOrDefaultAsync(t => t.Id == id);

        return new TodoTask()
        {

        }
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
            FirstOrDefaultAsync(t => t.Id == entity.Id);
    }
}
