using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface ITodoListDatabaseService : ICrudDatabaseService<TodoList>, IPaginatedDatabaseService<TodoList>
    {
        Task AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        Task RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        Task<TodoList?> GetByIdIncludingTasksAsync(long id, CancellationToken? token = default!);

        Task<bool> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = default!);
    }
}
