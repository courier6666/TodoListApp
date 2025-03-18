using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoListWebApiService : ICrudWebApiService<TodoList>, IPaginatedWebApiService<TodoList>
{
    Task<Result<IEnumerable<TodoTask>>> GetTodoTasksOfTodoListByIdAsync(long todoListId);

    Task<Result<PagingInfo<TodoTask>>> GetPaginatedTodoTasksOfTodoListByIdAsync(long todoListId, int page, int pageLength);

    Task<Result<TodoList>> GetByIdWithTasksAsync(long todoListId);
}
