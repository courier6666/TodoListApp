using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Interfaces.Exceptions;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Service class responsible for handling CRUD operations for TodoList entities in the database.
    /// </summary>
    public class TodoListDatabaseService : ITodoListDatabaseService
    {
        private readonly TodoListDbContext dbContext;

        private readonly IUserContextRetrievalHelper userContextRetrievalHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
        /// </summary>
        /// <param name="dbContext">The <see cref="TodoListDbContext"/> instance for database operations.</param>
        /// <param name="userContextRetrievalHelper">Helper service for retrieving user context.</param>
        public TodoListDatabaseService(TodoListDbContext dbContext, IUserContextRetrievalHelper userContextRetrievalHelper)
        {
            ArgumentNullException.ThrowIfNull(dbContext);

            this.dbContext = dbContext;
            this.userContextRetrievalHelper = userContextRetrievalHelper;
        }

        /// <summary>
        /// Adds a new TodoList entity to the database synchronously.
        /// </summary>
        /// <param name="entity">The <see cref="TodoList"/> entity to be added.</param>
        /// <exception cref="ArgumentNullException">Thrown if the provided <paramref name="entity"/> is null.</exception>
        public void Add(TodoList entity)
        {
            ValidateEntity(entity);

            var newEntity = entity.MapToTodoListEntity();
            _ = this.dbContext.TodoLists.Add(newEntity);
        }

        /// <summary>
        /// Adds a new TodoList entity to the database asynchronously.
        /// </summary>
        /// <param name="entity">The <see cref="TodoList"/> entity to be added.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous add operation.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the provided <paramref name="entity"/> is null.</exception>
        public async Task AddAsync(TodoList entity, CancellationToken? token = null)
        {
            ValidateEntity(entity);

            var newEntity = entity.MapToTodoListEntity();
            _ = await this.dbContext.TodoLists.AddAsync(newEntity, token ?? CancellationToken.None);
        }

        /// <summary>
        /// Deletes a TodoList entity from the database by its ID.
        /// </summary>
        /// <param name="id">The ID of the TodoList to be deleted.</param>
        /// <returns>True if the TodoList was found and deleted; otherwise, false.</returns>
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

        /// <summary>
        /// Retrieves all TodoList entities asynchronously.
        /// </summary>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A collection of <see cref="TodoList"/> entities, including the permission information on whether each TodoList can be edited.</returns>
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

        /// <summary>
        /// Retrieves a paginated list of TodoList entities asynchronously.
        /// </summary>
        /// <param name="page">The page number to retrieve (1-based index).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A <see cref="PagingInfo{T}"/> containing the TodoLists for the requested page, along with the total count of TodoLists.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when either <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to zero.</exception>
        public async Task<PagingInfo<TodoList>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
        {
            ValidatePaging(page, pageLength);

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

        /// <summary>
        /// Retrieves a TodoList by its ID asynchronously, including information about whether the user is allowed to edit it.
        /// </summary>
        /// <param name="id">The ID of the TodoList to retrieve.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A <see cref="TodoList"/> entity if found, otherwise <c>null</c>.</returns>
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

        /// <summary>
        /// Retrieves a TodoList by its ID asynchronously, including its associated tasks, statuses, and tags, as well as information about whether the user is allowed to edit it.
        /// </summary>
        /// <param name="id">The ID of the TodoList to retrieve.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A <see cref="TodoList"/> entity with related tasks, statuses, and tags if found, otherwise <c>null</c>.</returns>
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

        /// <summary>
        /// Checks if a user is allowed to edit a to-do list by verifying if the user is an editor of the list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list to check.</param>
        /// <param name="userId">The ID of the user to check for edit permissions.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns><c>true</c> if the user is allowed to edit the to-do list, otherwise <c>false</c>.</returns>
        /// <exception cref="EntityNotFoundException">Thrown when the to-do list is not found by the specified ID.</exception>
        public async Task<bool> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            ValidateDatabaseEntityNotFound(foundTodoList, todoListId);

            return (await this.dbContext.TodoListEditors.AsNoTracking().
                FirstOrDefaultAsync(e => e.TodoListId == todoListId && e.UserId == userId, token ?? CancellationToken.None)) != null;
        }

        /// <summary>
        /// Removes a user from the editors of a to-do list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list from which the editor should be removed.</param>
        /// <param name="userId">The ID of the user to be removed from the editors.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <exception cref="EntityNotFoundException">
        /// Thrown when the to-do list or the user is not found.
        /// </exception>
        public async Task RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            ValidateDatabaseEntityNotFound(foundTodoList, todoListId);

            var foundEditor = await this.dbContext.TodoListEditors.FirstOrDefaultAsync(e => e.TodoListId == todoListId && e.UserId == userId);

            ValidateDatabaseEntityEditorNotFound(foundEditor, userId, todoListId);

            _ = this.dbContext.TodoListEditors.Remove(foundEditor!);
        }

        /// <summary>
        /// Adds a user as an editor to a to-do list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list to add the editor to.</param>
        /// <param name="userId">The ID of the user to be added as an editor.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <exception cref="EntityNotFoundException">Thrown when the to-do list is not found by the specified ID.</exception>
        public async Task AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            ValidateDatabaseEntityNotFound(foundTodoList, todoListId);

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
        /// <param name="token">Optional cancellation token for the operation.</param>
        public async Task SaveAsync(CancellationToken? token = null)
        {
            _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
        }

        /// <summary>
        /// Updates a to-do list entity in the database.
        /// </summary>
        /// <param name="entity">The to-do list entity to update.</param>
        /// <returns><c>true</c> if the update was successful, otherwise <c>false</c>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the provided entity is null.</exception>
        public bool Update(TodoList entity)
        {
            ValidateEntity(entity);

            var foundTodolist = this.dbContext.TodoLists.Find(entity.Id);
            if (foundTodolist == null)
            {
                return false;
            }

            entity.MapToExistingTodoListEntity(foundTodolist);

            _ = this.dbContext.Update(foundTodolist);
            return true;
        }

        /// <summary>
        /// Retrieves all to-do lists for a specific user by their ID.
        /// </summary>
        /// <param name="userId">The ID of the user whose to-do lists are to be retrieved.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A collection of to-do lists associated with the specified user.</returns>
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

        /// <summary>
        /// Retrieves all to-do lists for a specific user by their ID with pagination support.
        /// </summary>
        /// <param name="userId">The ID of the user whose to-do lists are to be retrieved.</param>
        /// <param name="page">The page number to retrieve.</param>
        /// <param name="pageLength">The number of to-do lists per page.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A <see cref="PagingInfo{T}"/> object containing the paged to-do lists for the specified user.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the page or pageLength is less than or equal to zero.</exception>
        public async Task<PagingInfo<TodoList>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = null)
        {
            ValidatePaging(page, pageLength);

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

        /// <summary>
        /// Determines whether the specified users are allowed to edit a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list to check permissions for.</param>
        /// <param name="userIds">An array of user IDs to check whether they are allowed to edit the to-do list.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>A dictionary where the key is the user ID and the value is a boolean indicating if the user is allowed to edit the to-do list.</returns>
        /// <exception cref="EntityNotFoundException">Thrown if the to-do list with the specified ID is not found.</exception>
        public async Task<Dictionary<long, bool>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = null)
        {
            ValidateUserIds(userIds);

            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            ValidateDatabaseEntityNotFound(foundTodoList, todoListId);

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

        /// <summary>
        /// Retrieves the IDs of all users who are editors of a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list to retrieve editors for.</param>
        /// <param name="token">Optional cancellation token for the operation.</param>
        /// <returns>An array of user IDs who are editors of the specified to-do list.</returns>
        /// <exception cref="EntityNotFoundException">Thrown if the to-do list with the specified ID is not found.</exception>
        public async Task<long[]> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = null)
        {
            var foundTodoList = await this.dbContext.TodoLists.FindAsync(todoListId);

            ValidateDatabaseEntityNotFound(foundTodoList, todoListId);

            return await this.dbContext.TodoListEditors.
                AsNoTracking().
                Where(e => e.TodoListId == todoListId).
                Select(e => e.UserId).
                ToArrayAsync(token ?? CancellationToken.None);
        }

        private static void ValidateEntity(TodoList entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
        }

        private static void ValidateUserIds(long[] userIds)
        {
            ArgumentNullException.ThrowIfNull(userIds);
        }

        private static void ValidateDatabaseEntityNotFound(TodoListEntity? foundTodoList, long todoListId)
        {
            if (foundTodoList == null)
            {
                throw new EntityNotFoundException($"Todo list not found by id '{todoListId}'.");
            }
        }

        private static void ValidateDatabaseEntityEditorNotFound(TodoListEditorEntity? foundEditor, long userId, long todoListId)
        {
            if (foundEditor == null)
            {
                throw new EntityNotFoundException($"Failed to find editor with id '{userId}' in todo list with id '{todoListId}'.");
            }
        }

        private static void ValidatePaging(int page, int pageLength)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }
        }
    }
}
