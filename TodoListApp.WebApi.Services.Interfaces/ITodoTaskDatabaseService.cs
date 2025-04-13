using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Services.Models;
using TodoListApp.WebApi.Services.Models.Enums;

namespace TodoListApp.WebApi.Services.Interfaces;
public interface ITodoTaskDatabaseService : ICrudDatabaseService<TodoTask>, IPaginatedDatabaseService<TodoTask>
{
    Task<TodoTask?> GetByIdWithTodoListAsync(long id, CancellationToken? token = null);

    Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, string status, CancellationToken? token = null);

    Task<ChangeTaskStatusResult> ChangeTaskStatusAsync(long taskId, long statusId, CancellationToken? token = null);

    Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, string status, CancellationToken? token = null);

    Task<ChangeTaskStatusResult> ChangeAssignedTaskStatusAsync(long assigneeId, long taskId, long statusId, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>?> GetAllTasksForTodoListAsync(long todoListId, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>?> GetAllTasksForTodoListPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>> GetAllAssignedTasksAsync(long assigneeId, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>> GetAllAssignedTasksPaginatedAsync(long assigneeId, int page, int pageLength, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>> GetAllFilteredAssignedTasksAsync(long assigneeId, TodoTaskFilter? todoTaskFilter, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>> GetAllTodoTasksByTitleAsync(string title, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>?> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>?> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>?> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>?> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null);
}
