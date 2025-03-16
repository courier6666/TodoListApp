using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.MappingExtensions;

namespace TodoListApp.WebApi.Services
{
    public class TodoListDatabaseService : ITodoListDatabaseService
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

            var newEntity = entity.MapToTodoListEntity();
            this.dbContext.TodoLists.Add(newEntity);
        }

        public async Task AddAsync(TodoList entity, CancellationToken? token = null)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var newEntity = entity.MapToTodoListEntity();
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
                AsNoTracking().
                Select(t => t.MapToTodoList()).
                ToListAsync(token ?? CancellationToken.None);
        }

        public async Task<PagingInfo<TodoList>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

            return new PagingInfo<TodoList>()
            {
                Items = await this.dbContext.TodoLists.
                    AsNoTracking().
                    Skip((page - 1) * pageLength).
                    Take(pageLength).
                    Select(t => t.MapToTodoList()).
                    ToListAsync(token ?? CancellationToken.None),
                Page = page,
                PageLength = pageLength,
                TotalCount = this.dbContext.TodoLists.Count(),
            };
        }

        public async Task<TodoList?> GetByIdAsync(long id, CancellationToken? token = null)
        {
            var foundTodolist = await this.dbContext.TodoLists.
                AsNoTracking().
                FirstOrDefaultAsync(t => t.Id == id);

            if (foundTodolist == null)
            {
                return null;
            }

            return foundTodolist.MapToTodoList();
        }

        public async Task<TodoList?> GetByIdIncludingTasksAsync(long id, CancellationToken? token = null)
        {
            var foundTodolist = await this.dbContext.TodoLists.
                AsNoTracking().
                Include(t => t.Tasks).
                ThenInclude(t => t.Status).
                FirstOrDefaultAsync(t => t.Id == id);

            if (foundTodolist == null)
            {
                return null;
            }

            return foundTodolist.MapToTodoList();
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

            entity.MapToExistingTodoListEntity(foundTodolist);

            this.dbContext.Update(foundTodolist);
            return true;
        }
    }
}
