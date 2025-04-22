using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for operations on TodoTaskStatus entities, including CRUD operations.
    /// </summary>
    public interface ITodoTaskStatusDatabaseService : ICrudDatabaseService<TodoTaskStatus>
    {
    }
}
