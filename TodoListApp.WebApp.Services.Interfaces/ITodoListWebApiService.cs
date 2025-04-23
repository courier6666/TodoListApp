using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines the methods for interacting with to-do lists in a web API, including CRUD operations, pagination, and task management.
    /// </summary>
    public interface ITodoListWebApiService : ICrudWebApiService<TodoList>, IPaginatedWebApiService<TodoList>
    {
        /// <summary>
        /// Asynchronously retrieves all to-do tasks associated with a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of to-do tasks.</returns>
        Task<Result<IEnumerable<TodoTask>>> GetTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do tasks for a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="page">The page number to retrieve (1-based).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing paging information and the to-do tasks for the requested page.</returns>
        Task<Result<PagingInfo<TodoTask>>> GetPaginatedTodoTasksOfTodoListByIdAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves a to-do list along with its tasks by the to-do list's ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the to-do list and its associated tasks.</returns>
        Task<Result<TodoList>> GetByIdWithTasksAsync(long todoListId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously adds an editor to a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="userId">The ID of the user to be added as an editor.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        Task<Result> AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously removes an editor from a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="userId">The ID of the user to be removed as an editor.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        Task<Result> RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously checks if a user is allowed to edit a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a boolean value indicating whether the user is allowed to edit the to-do list.</returns>
        Task<Result<bool>> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously checks if multiple users are allowed to edit a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="userIds">An array of user IDs to check for permission.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a dictionary of user IDs and corresponding boolean values indicating whether each user is allowed to edit the to-do list.</returns>
        Task<Result<Dictionary<long, bool>>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves all to-do lists associated with a specific user by the user's ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of to-do lists for the specified user.</returns>
        Task<Result<IEnumerable<TodoList>>> GetAllOfUserByIdAsync(long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do lists associated with a specific user by the user's ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="page">The page number to retrieve (1-based).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing paging information and the to-do lists for the requested page.</returns>
        Task<Result<PagingInfo<TodoList>>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves the IDs of the editors for a specific to-do list by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing an array of user IDs representing the editors of the to-do list.</returns>
        Task<Result<long[]>> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = default!);
    }
}
