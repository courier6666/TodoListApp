using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services.Interfaces;
public interface ITodoTaskDatabaseService : ICrudDatabaseService<TodoTask>, IPaginatedDatabaseService<TodoTask>
{
    Task<bool> ChangeTaskStatusAsync(long taskId, string status, CancellationToken? token = null);

    Task<bool> ChangeTaskStatusAsync(long taskId, long statusId, CancellationToken? token = null);

    Task<IEnumerable<TodoTask>?> GetAllTasksForTodoListAsync(long todoListId, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>?> GetAllTasksForTodoListPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>?> GetAllAssignedTasksAsync(long assigneeId, CancellationToken? token = null);

    Task<PagingInfo<TodoTask>?> GetAllAssignedTasksPaginatedAsync(long assigneeId, int page, int pageLength, CancellationToken? token = null);
}
