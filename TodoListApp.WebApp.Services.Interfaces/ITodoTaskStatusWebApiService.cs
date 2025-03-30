using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoTaskStatusWebApiService
{
    Task<Result<IEnumerable<TodoTaskStatus>>> GetAllStatusesAsync(CancellationToken? token = null);
}
