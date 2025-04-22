using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for operations on TodoList entities, including CRUD, pagination, and additional business logic.
    /// </summary>
    public interface ITodoListDatabaseService : ICrudDatabaseService<TodoList>, IPaginatedDatabaseService<TodoList>
    {
        /// <summary>
        /// Asynchronously adds an editor to a specified TodoList.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="userId">The ID of the user to be added as an editor.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously removes an editor from a specified TodoList.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="userId">The ID of the user to be removed as an editor.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves a TodoList by its ID, including all associated tasks.
        /// </summary>
        /// <param name="id">The ID of the TodoList.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the TodoList object containing its tasks.</returns>
        Task<TodoList?> GetByIdIncludingTasksAsync(long id, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously checks if a specified user is allowed to edit a given TodoList.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="userId">The ID of the user to check.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a boolean indicating if the user is allowed to edit.</returns>
        Task<bool> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously checks if multiple users are allowed to edit a given TodoList.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="userIds">An array of user IDs to check.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a dictionary mapping each user ID to a boolean indicating if they are allowed to edit.</returns>
        Task<Dictionary<long, bool>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves all TodoLists associated with a specified user.
        /// </summary>
        /// <param name="userId">The ID of the user whose TodoLists to retrieve.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with an enumerable list of TodoLists.</returns>
        Task<IEnumerable<TodoList>> GetAllOfUserByIdAsync(long userId, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves all TodoLists associated with a specified user, with pagination.
        /// </summary>
        /// <param name="userId">The ID of the user whose TodoLists to retrieve.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of TodoLists per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoLists.</returns>
        Task<PagingInfo<TodoList>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves all editors of a specified TodoList by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with an array of user IDs who are editors of the TodoList.</returns>
        Task<long[]> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = default!);
    }
}
