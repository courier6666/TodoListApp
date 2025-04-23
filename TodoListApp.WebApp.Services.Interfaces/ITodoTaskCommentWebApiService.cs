using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines methods for interacting with to-do task comments in a web API, including CRUD operations, pagination, and retrieving associated task information.
    /// </summary>
    public interface ITodoTaskCommentWebApiService : ICrudWebApiService<TodoTaskComment>, IPaginatedWebApiService<TodoTaskComment>
    {
        /// <summary>
        /// Asynchronously retrieves a to-do task comment by its ID, along with the associated to-do task and to-do list.
        /// </summary>
        /// <param name="id">The ID of the to-do task comment.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the to-do task comment along with its associated task and list.</returns>
        Task<Result<TodoTaskComment>> GetByIdWithTodoTaskAndListAsync(long id, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all comments for a specific to-do task by its ID.
        /// </summary>
        /// <param name="todoTaskId">The ID of the to-do task.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of comments for the specified to-do task.</returns>
        Task<Result<IEnumerable<TodoTaskComment>>> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves a paginated list of comments for a specific to-do task by its ID.
        /// </summary>
        /// <param name="todoTaskId">The ID of the to-do task.</param>
        /// <param name="page">The page number to retrieve (1-based).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing paging information and the comments for the requested page.</returns>
        Task<Result<PagingInfo<TodoTaskComment>>> GetAllCommentsForTaskPaginatedAsync(long todoTaskId, int page, int pageLength, CancellationToken? token = null);
    }
}
