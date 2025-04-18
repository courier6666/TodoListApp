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
    public class TodoTaskCommentDatabaseService : ITodoTaskCommentDatabaseService
    {
        private readonly TodoListDbContext dbContext;

        public TodoTaskCommentDatabaseService(TodoListDbContext dbContext)
        {
            ArgumentNullException.ThrowIfNull(dbContext);

            this.dbContext = dbContext;
        }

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

        public async Task<IEnumerable<TodoTaskComment>> GetAllAsync(CancellationToken? token = null)
        {
            return await this.dbContext.TodoTaskComments.
                AsNoTracking().
                OrderByDescending(c => c.CreatedAt).
                Select(c => c.MapToTodoTaskCommentOnly()).
                ToListAsync(token ?? CancellationToken.None);
        }

        public async Task<IEnumerable<TodoTaskComment>?> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null)
        {
            var foundTask = await this.dbContext.TodoTasks.
                FindAsync(todoTaskId, token ?? CancellationToken.None);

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
                FindAsync(todoTaskId, token ?? CancellationToken.None);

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

        public async Task<TodoTaskComment?> GetByIdAsync(long id, CancellationToken? token = null)
        {
            var foundComment = await this.dbContext.TodoTaskComments.
                AsNoTracking().
                FirstOrDefaultAsync(c => c.Id == id, token ?? CancellationToken.None);

            return foundComment?.MapToTodoTaskCommentOnly();
        }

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

        public void Save()
        {
            _ = this.dbContext.SaveChanges();
        }

        public async Task SaveAsync(CancellationToken? token = null)
        {
            _ = await this.dbContext.SaveChangesAsync(token ?? CancellationToken.None);
        }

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
