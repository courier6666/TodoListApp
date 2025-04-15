using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoListWebApiService : ICrudWebApiService<TodoList>, IPaginatedWebApiService<TodoList>
{
    Task<Result<IEnumerable<TodoTask>>> GetTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetPaginatedTodoTasksOfTodoListByIdAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

    Task<Result<TodoList>> GetByIdWithTasksAsync(long todoListId, CancellationToken? token = null);

    Task<Result<bool>> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = null);
}
