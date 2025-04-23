using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines methods for searching and retrieving to-do tasks by their associated tag(s) through a web API, including pagination support.
    /// </summary>
    public interface ITodoTaskSearchByTagWebApiService
    {
        /// <summary>
        /// Asynchronously retrieves all to-do tasks associated with a specific tag ID.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the to-do task tag.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of to-do tasks associated with the specified tag ID.</returns>
        Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do tasks associated with a specific tag ID.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the to-do task tag.</param>
        /// <param name="page">The page number to retrieve (1-based).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing paging information and the to-do tasks for the requested page, associated with the specified tag ID.</returns>
        Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all to-do tasks associated with a specific tag name.
        /// </summary>
        /// <param name="todoTaskTagName">The name of the to-do task tag.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of to-do tasks associated with the specified tag name.</returns>
        Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do tasks associated with a specific tag name.
        /// </summary>
        /// <param name="todoTaskTagName">The name of the to-do task tag.</param>
        /// <param name="page">The page number to retrieve (1-based).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing paging information and the to-do tasks for the requested page, associated with the specified tag name.</returns>
        Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null);
    }
}
