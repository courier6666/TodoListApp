using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface ITodoTaskTagDatabaseService : ICrudDatabaseService<TodoTaskTag>, IPaginatedDatabaseService<TodoTaskTag>
    {
        Task<ModifyTodoTaskTagsResult> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        Task<ModifyTodoTaskTagsResult> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null);

        Task<ModifyTodoTaskTagsResult> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        Task<TodoTaskTag?> GetByTagNameAsync(string tagName, CancellationToken? token = null);

        Task<IEnumerable<TodoTaskTag>?> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null);

        Task<IEnumerable<TodoTaskTag>?> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null);
    }
}
