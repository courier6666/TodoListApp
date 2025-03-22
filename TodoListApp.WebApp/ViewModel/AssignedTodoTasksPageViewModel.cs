using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class AssignedTodoTasksPageViewModel
{
    public IEnumerable<TodoTaskModel> PagedTodoTasks { get; set; } = default!;

    public PagingInfoModel PagingInfo { get; set; } = default!;

    public TodoTaskFilter TodoTaskFilter { get; set; } = default!;
}
