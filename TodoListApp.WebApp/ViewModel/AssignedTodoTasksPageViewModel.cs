using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class AssignedTodoTasksPageViewModel
{
    public IEnumerable<TodoTaskModel> PagedTodoLists { get; set; }

    public PagingInfoModel PagingInfo { get; set; }
}
