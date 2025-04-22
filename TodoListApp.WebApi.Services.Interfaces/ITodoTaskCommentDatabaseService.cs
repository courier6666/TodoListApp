using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for operations on TodoTaskComment entities, including CRUD, pagination, and additional business logic.
    /// </summary>
    public interface ITodoTaskCommentDatabaseService : IPaginatedDatabaseService<TodoTaskComment>, ICrudDatabaseService<TodoTaskComment>
    {
        /// <summary>
        /// Asynchronously retrieves a TodoTaskComment by its ID, including the associated TodoTask and TodoList.
        /// </summary>
        /// <param name="id">The ID of the TodoTaskComment.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the TodoTaskComment object including its TodoTask and TodoList.</returns>
        Task<TodoTaskComment?> GetByIdWithTodoTaskAndTodoListAsync(long id, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all comments associated with a specific TodoTask.
        /// </summary>
        /// <param name="todoTaskId">The ID of the TodoTask.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with an enumerable list of TodoTaskComments.</returns>
        Task<IEnumerable<TodoTaskComment>?> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all comments associated with a specific TodoTask, with pagination.
        /// </summary>
        /// <param name="todoTaskId">The ID of the TodoTask.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of comments per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoTaskComments.</returns>
        Task<PagingInfo<TodoTaskComment>?> GetAllCommentsForTaskPaginatedAsync(long todoTaskId, int page, int pageLength, CancellationToken? token = null);
    }
}
