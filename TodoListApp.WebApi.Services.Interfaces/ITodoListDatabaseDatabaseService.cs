using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface ITodoListDatabaseDatabaseService : ICrudDatabaseService<TodoList>, IPaginatedDatabaseService<TodoList>
    {
    }
}
