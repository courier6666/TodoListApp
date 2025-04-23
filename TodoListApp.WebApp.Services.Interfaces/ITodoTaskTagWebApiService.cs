using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines methods for managing to-do task tags through a web API.
    /// </summary>
    public interface ITodoTaskTagWebApiService : ICrudWebApiService<TodoTaskTag>, IPaginatedWebApiService<TodoTaskTag>
    {
        /// <summary>
        /// Adds an existing tag to a to-do task.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the tag to be added.</param>
        /// <param name="todoTaskId">The ID of the to-do task to which the tag will be added.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Adds a new tag to a to-do task.
        /// </summary>
        /// <param name="todoTaskTag">The new tag to be added.</param>
        /// <param name="todoTaskId">The ID of the to-do task to which the new tag will be added.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Removes a tag from a to-do task.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the tag to be removed.</param>
        /// <param name="todoTaskId">The ID of the to-do task from which the tag will be removed.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a to-do task tag by its name.
        /// </summary>
        /// <param name="tagName">The name of the tag to retrieve.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the requested to-do task tag.</returns>
        Task<Result<TodoTaskTag>> GetByTagNameAsync(string tagName, CancellationToken? token = null);

        /// <summary>
        /// Retrieves all tags that are assigned to a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to retrieve assigned tags for.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of tags assigned to the to-do task.</returns>
        Task<Result<IEnumerable<TodoTaskTag>>> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null);

        /// <summary>
        /// Retrieves all tags that are not assigned to a specific to-do task.
        /// </summary>
        /// <param name="taskId">The ID of the to-do task to retrieve unassigned tags for.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of unassigned tags for the to-do task.</returns>
        Task<Result<IEnumerable<TodoTaskTag>>> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null);
    }
}
