using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.MappingExtensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides database operations for managing comments on to-do tasks.
    /// </summary>
    public class TodoTaskCommentDatabaseService : ITodoTaskCommentDatabaseService
    {
        private readonly TodoListDbContext dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskCommentDatabaseService"/> class.
        /// </summary>
        /// <param name="dbContext">The <see cref="TodoListDbContext"/> instance used to interact with the database.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="dbContext"/> is <c>null</c>.</exception>
        public TodoTaskCommentDatabaseService(TodoListDbContext dbContext)
        {
            ArgumentNullException.ThrowIfNull(dbContext);

            this.dbContext = dbContext;
        }

        /// <summary>
        /// Adds a new comment to a to-do task.
        /// </summary>
        /// <param name="entity">The <see cref="TodoTaskComment"/> entity to be added.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Thrown if the task with the specified ID does not exist.</exception>
        public void Add(TodoTaskComment entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            if (this.dbContext.TodoTasks.Find(entity.TaskId) == null)
            {
                throw new ArgumentException($"Task by id '{entity.TaskId}' not found!");
            }

            var newEntity = entity.MapToTodoTaskCommentEntity();
            _ = this.dbContext.Add(newEntity);
        }

        /// <summary>
        /// Asynchronously adds a new comment to a to-do task.
        /// </summary>
        /// <param name="entity">The <see cref="TodoTaskComment"/> entity to be added.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Thrown if the task with the specified ID does not exist.</exception>
        public async Task AddAsync(TodoTaskComment entity, CancellationToken? token = null)
        {
            ArgumentNullException.ThrowIfNull(entity);

            if (await this.dbContext.TodoTasks.FindAsync(entity.TaskId) == null)
            {
                throw new ArgumentException($"Task by id '{entity.TaskId}' not found!");
            }

            var newEntity = entity.MapToTodoTaskCommentEntity();
            _ = await this.dbContext.AddAsync(newEntity, token ?? CancellationToken.None);
        }

        /// <summary>
        /// Deletes a comment by its ID.
        /// </summary>
        /// <param name="id">The ID of the comment to delete.</param>
        /// <returns><c>true</c> if the comment was successfully deleted; otherwise, <c>false</c>.</returns>
        public bool DeleteById(long id)
        {
            var foundComment = this.dbContext.TodoTaskComments.Find(id);
            if (foundComment == null)
            {
                return false;
            }

            _ = this.dbContext.TodoTaskComments.Remove(foundComment);
            return true;
        }

        /// <summary>
        /// Retrieves all to-do task comments, ordered by creation date in descending order.
        /// </summary>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous operation, containing the list of <see cref="TodoTaskComment"/> objects.</returns>
        public async Task<IEnumerable<TodoTaskComment>> GetAllAsync(CancellationToken? token = null)
        {
            return await this.dbContext.TodoTaskComments.
                AsNoTracking().
                OrderByDescending(c => c.CreatedAt).
                Select(c => c.MapToTodoTaskCommentOnly()).
                ToListAsync(token ?? CancellationToken.None);
        }

        /// <summary>
        /// Retrieves all comments for a specific to-do task.
        /// </summary>
        /// <param name="todoTaskId">The ID of the to-do task for which comments are to be retrieved.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A list of <see cref="TodoTaskComment"/> objects for the given to-do task, or <c>null</c> if no task is found.</returns>
        public async Task<IEnumerable<TodoTaskComment>?> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null)
        {
            var foundTask = await this.dbContext.TodoTasks.
                FindAsync(todoTaskId);

            if (foundTask == null)
            {
                return null;
            }

            return await this.dbContext.TodoTaskComments.
                AsNoTracking().
                Where(c => c.TaskId == todoTaskId).
                OrderByDescending(c => c.CreatedAt).
                Select(c => c.MapToTodoTaskCommentOnly()).
                ToListAsync(token ?? CancellationToken.None);
        }

        /// <summary>
        /// Retrieves paginated comments for a specific to-do task.
        /// </summary>
        /// <param name="todoTaskId">The ID of the to-do task for which comments are to be retrieved.</param>
        /// <param name="page">The page number to retrieve.</param>
        /// <param name="pageLength">The number of comments per page.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A <see cref="PagingInfo{TodoTaskComment}"/> containing the paginated comments for the to-do task, or <c>null</c> if no task is found.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
        public async Task<PagingInfo<TodoTaskComment>?> GetAllCommentsForTaskPaginatedAsync(long todoTaskId, int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            var foundTask = await this.dbContext.TodoTasks.
                FindAsync(todoTaskId);

            if (foundTask == null)
            {
                return null;
            }

            var query = this.dbContext.TodoTaskComments.
                AsNoTracking().
                Where(c => c.TaskId == todoTaskId).
                OrderByDescending(c => c.CreatedAt);

            var totalCount = await query.CountAsync(token ?? CancellationToken.None);

            var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
                .Select(c => c.MapToTodoTaskCommentOnly()).ToListAsync(token ?? CancellationToken.None);

            return new PagingInfo<TodoTaskComment>(pagedItems, totalCount, page, pageLength);
        }

        /// <summary>
        /// Retrieves all comments in the database, paginated.
        /// </summary>
        /// <param name="page">The page number to retrieve.</param>
        /// <param name="pageLength">The number of comments per page.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A <see cref="PagingInfo{TodoTaskComment}"/> containing the paginated comments in the database.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
        public async Task<PagingInfo<TodoTaskComment>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            var query = this.dbContext.TodoTaskComments.
                AsNoTracking().
                OrderByDescending(c => c.CreatedAt);

            var totalCount = await query.CountAsync(token ?? CancellationToken.None);

            var pagedItems = await query.Skip((page - 1) * pageLength).Take(pageLength)
                .Select(c => c.MapToTodoTaskCommentOnly()).ToListAsync(token ?? CancellationToken.None);

            return new PagingInfo<TodoTaskComment>(pagedItems, totalCount, page, pageLength);
        }

        /// <summary>
        /// Retrieves a comment by its unique ID.
        /// </summary>
        /// <param name="id">The ID of the comment to retrieve.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A <see cref="TodoTaskComment"/> object if found, otherwise <c>null</c>.</returns>
        public async Task<TodoTaskComment?> GetByIdAsync(long id, CancellationToken? token = null)
        {
            var foundComment = await this.dbContext.TodoTaskComments.
                AsNoTracking().
                FirstOrDefaultAsync(c => c.Id == id, token ?? CancellationToken.None);

            return foundComment?.MapToTodoTaskCommentOnly();
        }

        /// <summary>
        /// Retrieves a comment along with its associated TodoTask and TodoList by comment ID.
        /// </summary>
        /// <param name="id">The ID of the comment to retrieve.</param>
        /// <param name="token">Optional cancellation token to cancel the operation.</param>
        /// <returns>A <see cref="TodoTaskComment"/> object with related TodoTask and TodoList if found, otherwise <c>null</c>.</returns>
        public async Task<TodoTaskComment?> GetByIdWithTodoTaskAndTodoListAsync(long id, CancellationToken? token = null)
        {
            var foundComment = await this.dbContext.TodoTaskComments.
                Include(c => c.Task).
                    ThenInclude(t => t.TodoList).
                Include(c => c.Task).
                    ThenInclude(t => t.Status).
                AsNoTracking().
                FirstOrDefaultAsync(c => c.Id == id);

            if (foundComment == null)
            {
                return null;
            }

            return foundComment.MapToTodoTaskComment();
        }

        /// <summary>
        /// Saves all changes made in the context to the database.
        /// </summary>
        public void Save()
        {
            _ = this.dbContext.SaveChanges();
        }

        /// <summary>
        /// Asynchronously saves all changes made in the context to the database.
        /// </summary>
        public async Task SaveAsync(CancellationToken? token = null)
        {
            _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
        }

        /// <summary>
        /// Updates an existing comment in the database.
        /// </summary>
        public bool Update(TodoTaskComment entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var foundTodoTaskComment = this.dbContext.TodoTaskComments.Find(entity.Id);
            if (foundTodoTaskComment == null)
            {
                return false;
            }

            entity.MapToExistingTodoTaskCommentEntity(foundTodoTaskComment);

            _ = this.dbContext.Update(foundTodoTaskComment);
            return true;
        }
    }
}
