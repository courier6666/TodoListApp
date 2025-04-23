using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines methods for managing to-do tasks through a web API.
    /// </summary>
    public interface ITodoTaskWebApiService : ICrudWebApiService<TodoTask>, IPaginatedWebApiService<TodoTask>
    {
        /// <summary>
        /// Retrieves a to-do task by its ID along with its associated to-do list.
        /// </summary>
        /// <param name="id">The ID of the to-do task to retrieve.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the to-do task with its associated to-do list.</returns>
        Task<Result<TodoTask>> GetByIdWithListAsync(long id, CancellationToken? token = null);

        /// <summary>
        /// Changes the status of a to-do task using the status ID.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to update.</param>
        /// <param name="statusId">The ID of the new status for the task.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> ChangeTaskStatusWithStatusIdAsync(long taskId, long statusId, CancellationToken? token = null);

        /// <summary>
        /// Changes the status of a to-do task using the status name.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to update.</param>
        /// <param name="statusName">The name of the new status for the task.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> ChangeTaskStatusWithStatusNameAsync(long taskId, string statusName, CancellationToken? token = null);

        /// <summary>
        /// Changes the status of an assigned to-do task using the status ID.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to update.</param>
        /// <param name="statusId">The ID of the new status for the task.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> ChangeAssignedTaskStatusWithStatusIdAsync(long taskId, long statusId, CancellationToken? token = null);

        /// <summary>
        /// Changes the status of an assigned to-do task using the status name.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to update.</param>
        /// <param name="statusName">The name of the new status for the task.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> ChangeAssignedTaskStatusWithStatusNameAsync(long taskId, string statusName, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a paginated list of filtered assigned to-do tasks for a specific user.
        /// </summary>
        /// <param name="assigneedId">The ID of the user assigned to the tasks.</param>
        /// <param name="todoTaskFilter">An optional filter for the to-do tasks.</param>
        /// <param name="page">The page number for pagination.</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the paginated list of assigned to-do tasks.</returns>
        Task<Result<PagingInfo<TodoTask>>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a list of filtered assigned to-do tasks for a specific user.
        /// </summary>
        /// <param name="assigneedId">The ID of the user assigned to the tasks.</param>
        /// <param name="todoTaskFilter">An optional filter for the to-do tasks.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the list of assigned to-do tasks.</returns>
        Task<Result<IEnumerable<TodoTask>>> GetAllFilteredAssignedTasksAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a paginated list of to-do tasks filtered by title.
        /// </summary>
        /// <param name="title">The title to filter the to-do tasks by.</param>
        /// <param name="page">The page number for pagination.</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the paginated list of to-do tasks.</returns>
        Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a list of to-do tasks filtered by title.
        /// </summary>
        /// <param name="title">The title to filter the to-do tasks by.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the list of to-do tasks.</returns>
        Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTitleAsync(string title, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a paginated list of to-do tasks for a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list to retrieve tasks for.</param>
        /// <param name="page">The page number for pagination.</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the paginated list of to-do tasks.</returns>
        Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksOfTodoListByIdPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a list of to-do tasks for a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The ID of the to-do list to retrieve tasks for.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the list of to-do tasks.</returns>
        Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null);
    }
}
