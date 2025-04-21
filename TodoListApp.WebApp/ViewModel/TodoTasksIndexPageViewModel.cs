using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoTasksIndexPageViewModel
{
    public IEnumerable<TodoTaskModel> PagedTodoTasks { get; set; } = default!;

    public string? Prompt { get; set; }

    public PagingInfoModel PagingInfo { get; set; } = default!;

    public string? SearchResultLabel { get; set; }
}
