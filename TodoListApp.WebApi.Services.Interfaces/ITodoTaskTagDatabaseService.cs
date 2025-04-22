using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for operations on TodoTaskTag entities, including CRUD operations and tag-task associations.
    /// </summary>
    public interface ITodoTaskTagDatabaseService : ICrudDatabaseService<TodoTaskTag>, IPaginatedDatabaseService<TodoTaskTag>
    {
        /// <summary>
        /// Adds an existing tag to a TodoTask.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the TodoTaskTag to add.</param>
        /// <param name="todoTaskId">The ID of the TodoTask to associate the tag with.</param>
        /// <param name="token">Optional cancellation token.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        Task<ModifyTodoTaskTagsResult> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Adds a new tag to a TodoTask.
        /// </summary>
        /// <param name="todoTaskTag">The new TodoTaskTag to add.</param>
        /// <param name="todoTaskId">The ID of the TodoTask to associate the new tag with.</param>
        /// <param name="token">Optional cancellation token.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        Task<ModifyTodoTaskTagsResult> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Removes a tag from a TodoTask.
        /// </summary>
        /// <param name="todoTaskTagId">The ID of the TodoTaskTag to remove.</param>
        /// <param name="todoTaskId">The ID of the TodoTask to dissociate the tag from.</param>
        /// <param name="token">Optional cancellation token.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        Task<ModifyTodoTaskTagsResult> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        /// <summary>
        /// Retrieves a TodoTaskTag by its tag name.
        /// </summary>
        /// <param name="tagName">The name of the tag to search for.</param>
        /// <param name="token">Optional cancellation token.</param>
        /// <returns>The TodoTaskTag, or null if not found.</returns>
        Task<TodoTaskTag?> GetByTagNameAsync(string tagName, CancellationToken? token = null);

        /// <summary>
        /// Retrieves all tags assigned to a specific TodoTask.
        /// </summary>
        /// <param name="taskId">The ID of the TodoTask to retrieve assigned tags for.</param>
        /// <param name="token">Optional cancellation token.</param>
        /// <returns>A collection of TodoTaskTags associated with the task.</returns>
        Task<IEnumerable<TodoTaskTag>?> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null);

        /// <summary>
        /// Retrieves all tags that are not assigned to a specific TodoTask.
        /// </summary>
        /// <param name="taskId">The ID of the TodoTask to retrieve unassigned tags for.</param>
        /// <param name="token">Optional cancellation token.</param>
        /// <returns>A collection of TodoTaskTags not assigned to the task.</returns>
        Task<IEnumerable<TodoTaskTag>?> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null);
    }
}
