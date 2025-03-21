using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;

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
            _ = this.dbContext.TodoLists.Add(newEntity);
        }

        public async Task AddAsync(TodoList entity, CancellationToken? token = null)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var newEntity = entity.MapToTodoListEntity();
            _ = await this.dbContext.TodoLists.AddAsync(newEntity, token ?? CancellationToken.None);
        }

        public bool DeleteById(long id)
        {
            var foundTodoList = this.dbContext.TodoLists.Find(id);
            if (foundTodoList == null)
            {
                return false;
            }

            _ = this.dbContext.TodoLists.Remove(foundTodoList);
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

            var query = this.dbContext.TodoLists.AsNoTracking();

            var totalCount = await query.CountAsync(token ?? CancellationToken.None);

            var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
                .Select(t => t.MapToTodoList()).ToListAsync(token ?? CancellationToken.None);

            return new PagingInfo<TodoList>(pagedItems, totalCount, page, pageLength);
        }

        public async Task<TodoList?> GetByIdAsync(long id, CancellationToken? token = null)
        {
            var foundTodolist = await this.dbContext.TodoLists.
                AsNoTracking().
                FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None);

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
                Include(t => t.Tasks).
                    ThenInclude(t => t.Tags).
                FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None);

            if (foundTodolist == null)
            {
                return null;
            }

            return foundTodolist.MapToTodoList();
        }

        public void Save()
        {
            _ = this.dbContext.SaveChanges();
        }

        public async Task SaveAsync(CancellationToken? token = null)
        {
            _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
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

            _ = this.dbContext.Update(foundTodolist);
            return true;
        }
    }
}
