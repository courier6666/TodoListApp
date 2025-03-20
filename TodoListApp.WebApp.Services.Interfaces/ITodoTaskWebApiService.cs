using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoTaskWebApiService : ICrudWebApiService<TodoTask>, IPaginatedWebApiService<TodoTask>
{
    Task<Result> ChangeTaskStatusWithStatusIdAsync(long taskId, long statusId);

    Task<Result> ChangeTaskStatusWithStatusNameAsync(long taskId, string statusName);

    Task<Result> ChangeAssignedTaskStatusWithStatusIdAsync(long assigneeId, long taskId, long statusId);

    Task<Result> ChangeAssignedTaskStatusWithStatusNameAsync(long assigneeId, long taskId, string statusName);

    Task<Result<PagingInfo<TodoTask>>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, int page, int pageLength);

    Task<Result<IEnumerable<TodoTask>>> GetAllFilteredAssignedTasksAsync(long assigneedId, TodoTaskFilter? todoTaskFilter);

    Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength);

    Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTitleAsync(string title);
}
