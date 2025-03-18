using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface ITodoListDatabaseService : ICrudDatabaseService<TodoList>, IPaginatedDatabaseService<TodoList>
    {
        Task<TodoList?> GetByIdIncludingTasksAsync(long id, CancellationToken? token = default!);
    }
}
