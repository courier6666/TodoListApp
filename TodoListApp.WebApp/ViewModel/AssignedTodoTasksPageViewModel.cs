using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class AssignedTodoTasksPageViewModel
{
    public IEnumerable<TodoTaskModel> PagedTodoTasks { get; set; }

    public PagingInfoModel PagingInfo { get; set; }

    public TodoTaskFilter TodoTaskFilter { get; set; }
}
