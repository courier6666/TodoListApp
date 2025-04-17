using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoTaskWebApiService : ICrudWebApiService<TodoTask>, IPaginatedWebApiService<TodoTask>
{
    Task<Result<TodoTask>> GetByIdWithListAsync(long id, CancellationToken? token = null);

    Task<Result> ChangeTaskStatusWithStatusIdAsync(long taskId, long statusId, CancellationToken? token = null);

    Task<Result> ChangeTaskStatusWithStatusNameAsync(long taskId, string statusName, CancellationToken? token = null);

    Task<Result> ChangeAssignedTaskStatusWithStatusIdAsync(long taskId, long statusId, CancellationToken? token = null);

    Task<Result> ChangeAssignedTaskStatusWithStatusNameAsync(long taskId, string statusName, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null);

    Task<Result<IEnumerable<TodoTask>>> GetAllFilteredAssignedTasksAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength, CancellationToken? token = null);

    Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTitleAsync(string title, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksOfTodoListByIdPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

    Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null);
}
