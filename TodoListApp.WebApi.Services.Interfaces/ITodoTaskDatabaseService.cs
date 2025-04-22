using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for operations on TodoTask entities, including CRUD, pagination, status changes, and task filtering.
    /// </summary>
    public interface ITodoTaskDatabaseService : ICrudDatabaseService<TodoTask>, IPaginatedDatabaseService<TodoTask>
    {
        /// <summary>
        /// Asynchronously retrieves a TodoTask by its ID, including the associated TodoList.
        /// </summary>
        /// <param name="id">The ID of the TodoTask.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the TodoTask object including its TodoList.</returns>
        Task<TodoTask?> GetByIdWithTodoListAsync(long id, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously changes the status of a TodoTask by its ID and status string.
        /// </summary>
        /// <param name="taskId">The ID of the TodoTask.</param>
        /// <param name="status">The new status for the TodoTask.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the result of the status change.</returns>
        Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, string status, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously changes the status of a TodoTask by its ID and status ID.
        /// </summary>
        /// <param name="taskId">The ID of the TodoTask.</param>
        /// <param name="statusId">The ID of the new status for the TodoTask.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the result of the status change.</returns>
        Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, long statusId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously changes the status of a TodoTask assigned to a specific user.
        /// </summary>
        /// <param name="assigneeId">The ID of the assignee.</param>
        /// <param name="taskId">The ID of the TodoTask.</param>
        /// <param name="status">The new status for the TodoTask.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the result of the status change.</returns>
        Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, string status, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously changes the status of a TodoTask assigned to a specific user by status ID.
        /// </summary>
        /// <param name="assigneeId">The ID of the assignee.</param>
        /// <param name="taskId">The ID of the TodoTask.</param>
        /// <param name="statusId">The ID of the new status for the TodoTask.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the result of the status change.</returns>
        Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, long statusId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all tasks for a specific TodoList by its ID.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a list of TodoTasks associated with the TodoList.</returns>
        Task<IEnumerable<TodoTask>?> GetAllTasksForTodoListAsync(long todoListId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all tasks for a specific TodoList by its ID, with pagination.
        /// </summary>
        /// <param name="todoListId">The ID of the TodoList.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoTasks.</returns>
        Task<PagingInfo<TodoTask>?> GetAllTasksForTodoListPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all tasks assigned to a specific user.
        /// </summary>
        /// <param name="assigneeId">The ID of the assignee.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a list of TodoTasks assigned to the user.</returns>
        Task<IEnumerable<TodoTask>> GetAllAssignedTasksAsync(long assigneeId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all tasks assigned to a specific user, with pagination.
        /// </summary>
        /// <param name="assigneeId">The ID of the assignee.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoTasks.</returns>
        Task<PagingInfo<TodoTask>> GetAllAssignedTasksPaginatedAsync(long assigneeId, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all tasks assigned to a specific user, with filtering and pagination.
        /// </summary>
        /// <param name="assigneeId">The ID of the assignee.</param>
        /// <param name="todoTaskFilter">The filter criteria for the tasks.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing filtered and paginated TodoTasks.</returns>
        Task<PagingInfo<TodoTask>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all tasks assigned to a specific user, with filtering.
        /// </summary>
        /// <param name="assigneeId">The ID of the assignee.</param>
        /// <param name="todoTaskFilter">The filter criteria for the tasks.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a list of filtered TodoTasks assigned to the user.</returns>
        Task<IEnumerable<TodoTask>> GetAllFilteredAssignedTasksAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all TodoTasks with a specific title.
        /// </summary>
        /// <param name="title">The title of the TodoTasks.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a list of TodoTasks matching the title.</returns>
        Task<IEnumerable<TodoTask>> GetAllTodoTasksByTitleAsync(string title, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all TodoTasks with a specific title, with pagination.
        /// </summary>
        /// <param name="title">The title of the TodoTasks.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoTasks.</returns>
        Task<PagingInfo<TodoTask>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all TodoTasks associated with a specific TodoTaskTag by its ID.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the TodoTaskTag.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a list of TodoTasks associated with the TodoTaskTag.</returns>
        Task<IEnumerable<TodoTask>?> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all TodoTasks associated with a specific TodoTaskTag by its ID, with pagination.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the TodoTaskTag.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoTasks.</returns>
        Task<PagingInfo<TodoTask>?> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all TodoTasks associated with a specific TodoTaskTag by its name.
        /// </summary>
        /// <param name="todoTaskTagName">The name of the TodoTaskTag.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a list of TodoTasks associated with the TodoTaskTag.</returns>
        Task<IEnumerable<TodoTask>?> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all TodoTasks associated with a specific TodoTaskTag by its name, with pagination.
        /// </summary>
        /// <param name="todoTaskTagName">The name of the TodoTaskTag.</param>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of tasks per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing paginated TodoTasks.</returns>
        Task<PagingInfo<TodoTask>?> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null);
    }
}
