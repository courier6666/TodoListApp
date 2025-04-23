using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines a method for retrieving all to-do task statuses through a web API.
    /// </summary>
    public interface ITodoTaskStatusWebApiService
    {
        /// <summary>
        /// Asynchronously retrieves all available to-do task statuses.
        /// </summary>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of to-do task statuses.</returns>
        Task<Result<IEnumerable<TodoTaskStatus>>> GetAllStatusesAsync(CancellationToken? token = null);
    }
}
