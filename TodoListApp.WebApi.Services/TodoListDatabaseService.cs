using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services
{
    public class TodoListDatabaseService : ITodoListDatabaseDatabaseService
    {
        private readonly TodoListDbContext dbContext;

        public TodoListDatabaseService(TodoListDbContext dbContext)
        {
            ArgumentNullException.ThrowIfNull(dbContext);

            this.dbContext = dbContext;
        }

        public void Add(TodoList entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var newEntity = new TodoListEntity(entity.Id) { Title = entity.Title, Description = entity.Description, };
            this.dbContext.TodoLists.Add(newEntity);
        }

        public async Task AddAsync(TodoList entity, CancellationToken? token = null)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var newEntity = new TodoListEntity(entity.Id) { Title = entity.Title, Description = entity.Description, };
            await this.dbContext.TodoLists.AddAsync(newEntity, token ?? CancellationToken.None);
        }

        public bool DeleteById(long id)
        {
            var foundTodoList = this.dbContext.TodoLists.Find(id);
            if (foundTodoList == null)
            {
                return false;
            }

            this.dbContext.TodoLists.Remove(foundTodoList);
            return true;
        }

        public async Task<IEnumerable<TodoList>> GetAllAsync(CancellationToken? token = null)
        {
            return await this.dbContext.TodoLists.
                Select(t => new TodoList()
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                }).ToListAsync(token ?? CancellationToken.None);
        }

        public async Task<PagingInfo<TodoList>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

            return new PagingInfo<TodoList>()
            {
                Items = await this.dbContext.TodoLists.
                    Skip((page - 1) * pageLength).
                    Take(pageLength).
                    Select(t => new TodoList()
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                    }).
                    ToListAsync(token ?? CancellationToken.None),
                Page = page,
                PageLength = pageLength,
                TotalCount = this.dbContext.TodoLists.Count(),
            };
        }

        public async Task<TodoList?> GetByIdAsync(long id, CancellationToken? token = null)
        {
            var foundTodolist = await this.dbContext.TodoLists.
                Include(t => t.Tasks).
                    ThenInclude(t => t.Status).
                FirstOrDefaultAsync(t => t.Id == id);

            if (foundTodolist == null)
            {
                return null;
            }

            return new TodoList()
            {
                Id = foundTodolist.Id,
                Title = foundTodolist.Title,
                Description = foundTodolist.Description,
                Tasks = foundTodolist.Tasks.Select(t => new TodoTask()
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

                }).ToList(),
            };
        }

        public void Save()
        {
            this.dbContext.SaveChanges();
        }

        public async Task SaveAsync(CancellationToken? token = null)
        {
            await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
        }

        public bool Update(TodoList entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var foundTodolist = this.dbContext.TodoLists.Find(entity.Id);
            if (foundTodolist == null)
            {
                return false;
            }

            foundTodolist.Description = entity.Description;
            foundTodolist.Title = entity.Title;

            this.dbContext.Update(foundTodolist);
            return true;
        }
    }
}
