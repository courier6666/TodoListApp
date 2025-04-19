using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Interfaces.Exceptions;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services
{
    public class TodoListDatabaseService : ITodoListDatabaseService
    {
        private readonly TodoListDbContext dbContext;

        private readonly IUserContextRetrievalHelper userContextRetrievalHelper;

        public TodoListDatabaseService(TodoListDbContext dbContext, IUserContextRetrievalHelper userContextRetrievalHelper)
        {
            ArgumentNullException.ThrowIfNull(dbContext);

            this.dbContext = dbContext;
            this.userContextRetrievalHelper = userContextRetrievalHelper;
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
            if (this.userContextRetrievalHelper.IsAuthenticated)
            {
                var userId = this.userContextRetrievalHelper.Id;
                bool isAdmin = this.userContextRetrievalHelper.IsAdmin;

                return (await this.dbContext.TodoLists.
                    Include(t => t.Editors).
                    AsNoTracking().
                    Select(t => new
                    {
                        TodoList = new TodoList()
                        {
                            Id = t.Id,
                            Title = t.Title,
                            Description = t.Description,
                            AuthorId = t.AuthorId,
                        },
                        IsAllowedToEdit = t.Editors.Any(e => e.UserId == userId) || t.AuthorId == userId || isAdmin,
                    }).
                    ToListAsync(token ?? CancellationToken.None)).
                    Select(t =>
                    {
                        var todoList = t.TodoList;
                        todoList.IsAllowedToEdit = t.IsAllowedToEdit;
                        return todoList;
                    });
            }

            return await this.dbContext.TodoLists.
                AsNoTracking().
                Select(t => t.MapToTodoList()).
                ToListAsync(token ?? CancellationToken.None);
        }

        public async Task<PagingInfo<TodoList>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (this.userContextRetrievalHelper.IsAuthenticated)
            {
                var userId = this.userContextRetrievalHelper.Id;
                bool isAdmin = this.userContextRetrievalHelper.IsAdmin;

                var queryAuth = this.dbContext.TodoLists.AsNoTracking().Include(t => t.Editors);

                var totalCountAuth = await queryAuth.CountAsync(token ?? CancellationToken.None);

                var pagedItemsAuth = (await queryAuth.Skip((page - 1) * pageLength).Take(pageLength).
                    Select(t => new
                    {
                        TodoList = new TodoList()
                        {
                            Id = t.Id,
                            Title = t.Title,
                            Description = t.Description,
                            AuthorId = t.AuthorId,
                        },
                        IsAllowedToEdit = t.Editors.Any(e => e.UserId == userId) || t.AuthorId == userId || isAdmin,
                    }).
                    ToListAsync(token ?? CancellationToken.None)).
                    Select(t =>
                    {
                        var todoList = t.TodoList;
                        todoList.IsAllowedToEdit = t.IsAllowedToEdit;
                        return todoList;
                    });

                return new PagingInfo<TodoList>(pagedItemsAuth, totalCountAuth, page, pageLength);
            }

            var query = this.dbContext.TodoLists.AsNoTracking();

            var totalCount = await query.CountAsync(token ?? CancellationToken.None);

            var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
                .Select(t => t.MapToTodoList()).ToListAsync(token ?? CancellationToken.None);

            return new PagingInfo<TodoList>(pagedItems, totalCount, page, pageLength);
        }

        public async Task<TodoList?> GetByIdAsync(long id, CancellationToken? token = null)
        {
            TodoList? foundTodoList = null;

            if (this.userContextRetrievalHelper.IsAuthenticated)
            {
                var userId = this.userContextRetrievalHelper.Id;
                bool isAdmin = this.userContextRetrievalHelper.IsAdmin;

                var foundTodoListResult = await this.dbContext.TodoLists.
                    AsNoTracking().
                    Include(t => t.Editors).
                    Select(t => new
                    {
                        TodoList = new TodoList()
                        {
                            Id = t.Id,
                            Title = t.Title,
                            Description = t.Description,
                            AuthorId = t.AuthorId,
                        },
                        IsAllowedToEdit = t.Editors.Any(e => e.UserId == userId) || t.AuthorId == userId || isAdmin,
                    }).
                    FirstOrDefaultAsync(t => t.TodoList.Id == id, token ?? CancellationToken.None);

                foundTodoList = foundTodoListResult?.TodoList;
                if (foundTodoListResult != null)
                {
                    foundTodoList!.IsAllowedToEdit = foundTodoListResult.IsAllowedToEdit;
                }
            }
            else
            {
                foundTodoList = (await this.dbContext.TodoLists.
                    AsNoTracking().
                    FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None))?.MapToTodoList();
            }

            return foundTodoList;
        }

        public async Task<TodoList?> GetByIdIncludingTasksAsync(long id, CancellationToken? token = null)
        {
            TodoList? foundTodoList = null;

            if (this.userContextRetrievalHelper.IsAuthenticated)
            {
                var userId = this.userContextRetrievalHelper.Id;
                bool isAdmin = this.userContextRetrievalHelper.IsAdmin;

                var foundTodoListResult = await this.dbContext.TodoLists.
                    AsNoTracking().
                    Include(t => t.Editors).
                    Include(t => t.Tasks).
                        ThenInclude(t => t.Status).
                    Include(t => t.Tasks).
                        ThenInclude(t => t.Tags).
                    Select(t => new { TodoList = t, IsAllowedToEdit = t.Editors.Any(e => e.UserId == userId) || t.AuthorId == userId || isAdmin }).
                    FirstOrDefaultAsync(t => t.TodoList.Id == id, token ?? CancellationToken.None);

                foundTodoList = foundTodoListResult?.TodoList.MapToTodoList();
                if (foundTodoListResult != null)
                {
                    foundTodoList!.IsAllowedToEdit = foundTodoListResult.IsAllowedToEdit;
                }
            }
            else
            {
                foundTodoList = (await this.dbContext.TodoLists.
                    AsNoTracking().
                    Include(t => t.Tasks).
                        ThenInclude(t => t.Status).
                    Include(t => t.Tasks).
                        ThenInclude(t => t.Tags).
                    FirstOrDefaultAsync(t => t.Id == id, token ?? CancellationToken.None))?.MapToTodoList() ?? null;
            }

            return foundTodoList;
        }

        public async Task<bool> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            if (foundTodoList == null)
            {
                throw new EntityNotFoundException($"Todo list not found by id '{todoListId}'.");
            }

            return (await this.dbContext.TodoListEditors.AsNoTracking().
                FirstOrDefaultAsync(e => e.TodoListId == todoListId && e.UserId == userId, token ?? CancellationToken.None)) != null;
        }

        public async Task RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            if (foundTodoList == null)
            {
                throw new EntityNotFoundException($"Todo list not found by id '{todoListId}'.");
            }

            var foundEditor = await this.dbContext.TodoListEditors.FirstOrDefaultAsync(e => e.TodoListId == todoListId && e.UserId == userId);

            if (foundEditor == null)
            {
                throw new EntityNotFoundException($"Failed to find editor with id '{userId}' in todo list with id '{todoListId}'.");
            }

            _ = this.dbContext.TodoListEditors.Remove(foundEditor);
        }

        public async Task AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            if (foundTodoList == null)
            {
                throw new EntityNotFoundException($"Todo list not found by id '{todoListId}'.");
            }

            var foundEditor = await this.dbContext.TodoListEditors.FirstOrDefaultAsync(e => e.TodoListId == todoListId && e.UserId == userId);

            if (foundEditor != null)
            {
                return;
            }

            _ = await this.dbContext.TodoListEditors.AddAsync(new TodoListEditorEntity()
            {
                TodoListId = todoListId,
                UserId = userId,
            });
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

        public async Task<IEnumerable<TodoList>> GetAllOfUserByIdAsync(long userId, CancellationToken? token = null)
        {
            if (this.userContextRetrievalHelper.IsAuthenticated)
            {
                var currentUserId = this.userContextRetrievalHelper.Id;
                bool isAdmin = this.userContextRetrievalHelper.IsAdmin;

                return (await this.dbContext.TodoLists.
                    Include(t => t.Editors).
                    AsNoTracking().
                    Where(t => t.AuthorId == userId).
                    Select(t => new
                    {
                        TodoList = new TodoList()
                        {
                            Id = t.Id,
                            Title = t.Title,
                            Description = t.Description,
                            AuthorId = t.AuthorId,
                        },
                        IsAllowedToEdit = t.Editors.Any(e => e.UserId == currentUserId) || t.AuthorId == currentUserId || isAdmin,
                    }).
                    ToListAsync(token ?? CancellationToken.None)).
                    Select(t =>
                    {
                        var todoList = t.TodoList;
                        todoList.IsAllowedToEdit = t.IsAllowedToEdit;
                        return todoList;
                    });
            }

            return await this.dbContext.TodoLists.
                AsNoTracking().
                Where(t => t.AuthorId == userId).
                Select(t => t.MapToTodoList()).
                ToListAsync(token ?? CancellationToken.None);
        }

        public async Task<PagingInfo<TodoList>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (this.userContextRetrievalHelper.IsAuthenticated)
            {
                var currentUserId = this.userContextRetrievalHelper.Id;
                bool isAdmin = this.userContextRetrievalHelper.IsAdmin;

                var queryAuth = this.dbContext.TodoLists.Include(t => t.Editors).AsNoTracking().Where(t => t.AuthorId == userId);

                var totalCountAuth = await queryAuth.CountAsync(token ?? CancellationToken.None);

                var pagedItemsAuth = (await queryAuth.Skip((page - 1) * pageLength).Take(pageLength).
                    Select(t => new
                    {
                        TodoList = new TodoList()
                        {
                            Id = t.Id,
                            Title = t.Title,
                            Description = t.Description,
                            AuthorId = t.AuthorId,
                        },
                        IsAllowedToEdit = t.Editors.Any(e => e.UserId == currentUserId) || t.AuthorId == currentUserId || isAdmin,
                    }).
                    ToListAsync(token ?? CancellationToken.None)).
                    Select(t =>
                    {
                        var todoList = t.TodoList;
                        todoList.IsAllowedToEdit = t.IsAllowedToEdit;
                        return todoList;
                    });

                return new PagingInfo<TodoList>(pagedItemsAuth, totalCountAuth, page, pageLength);
            }

            var query = this.dbContext.TodoLists.AsNoTracking().Where(t => t.AuthorId == userId);

            var totalCount = await query.CountAsync(token ?? CancellationToken.None);

            var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
                .Select(t => t.MapToTodoList()).ToListAsync(token ?? CancellationToken.None);

            return new PagingInfo<TodoList>(pagedItems, totalCount, page, pageLength);
        }

        public async Task<Dictionary<long, bool>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = null)
        {
            ArgumentNullException.ThrowIfNull(userIds);

            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            if (foundTodoList == null)
            {
                throw new EntityNotFoundException($"Todo list not found by id '{todoListId}'.");
            }

            var result = new Dictionary<long, bool>();

            foreach (var userId in userIds)
            {
                _ = result.TryAdd(userId, false);
            }

            var allowedUsers = await this.dbContext.TodoListEditors.
                AsNoTracking().
                Where(e => e.TodoListId == todoListId && userIds.Contains(e.UserId)).
                Select(e => e.UserId).
                ToListAsync();

            foreach (var allowedUser in allowedUsers)
            {
                result[allowedUser] = true;
            }

            return result;
        }

        public async Task<long[]> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            if (foundTodoList == null)
            {
                throw new EntityNotFoundException($"Todo list not found by id '{todoListId}'.");
            }

            return await this.dbContext.TodoListEditors.
                AsNoTracking().
                Where(e => e.TodoListId == todoListId).
                Select(e => e.UserId).
                ToArrayAsync(token ?? CancellationToken.None);
        }
    }
}
