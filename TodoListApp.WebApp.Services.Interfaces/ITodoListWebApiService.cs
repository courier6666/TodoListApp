using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoListWebApiService : ICrudWebApiService<TodoList>, IPaginatedWebApiService<TodoList>
{
    Task<Result<IEnumerable<TodoTask>>> GetTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetPaginatedTodoTasksOfTodoListByIdAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

    Task<Result<TodoList>> GetByIdWithTasksAsync(long todoListId, CancellationToken? token = null);

    Task<Result> AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

    Task<Result> RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = default!);

    Task<Result<bool>> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = null);

    Task<Result<Dictionary<long, bool>>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = default!);

    Task<Result<IEnumerable<TodoList>>> GetAllOfUserByIdAsync(long userId, CancellationToken? token = default!);

    Task<Result<PagingInfo<TodoList>>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = default!);

    Task<Result<long[]>> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = default!);
}
