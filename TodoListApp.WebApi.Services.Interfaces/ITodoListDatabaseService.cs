using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface ITodoListDatabaseService : ICrudDatabaseService<TodoList>, IPaginatedDatabaseService<TodoList>
    {
        Task AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        Task RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

        Task<TodoList?> GetByIdIncludingTasksAsync(long id, CancellationToken? token = default!);

        Task<bool> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = default!);

        Task<Dictionary<long, bool>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = default!);

        Task<IEnumerable<TodoList>> GetAllOfUserByIdAsync(long userId, CancellationToken? token = default!);

        Task<PagingInfo<TodoList>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = default!);

        Task<long[]> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = default!);
    }
}
