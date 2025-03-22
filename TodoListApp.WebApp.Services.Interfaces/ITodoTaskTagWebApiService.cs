using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    public interface ITodoTaskTagWebApiService : ICrudWebApiService<TodoTaskTag>, IPaginatedWebApiService<TodoTaskTag>
    {
        Task<Result> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        Task<Result> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null);

        Task<Result> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null);

        Task<Result<TodoTaskTag>> GetByTagNameAsync(string tagName, CancellationToken? token = null);

        Task<Result<IEnumerable<TodoTaskTag>>> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null);

        Task<Result<IEnumerable<TodoTaskTag>>> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null);
    }
}
