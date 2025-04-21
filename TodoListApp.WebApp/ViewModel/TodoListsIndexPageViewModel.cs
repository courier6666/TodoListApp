using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoListsIndexPageViewModel
{
    public IEnumerable<TodoListModel> PagedTodoLists { get; set; } = default!;

    public PagingInfoModel PagingInfo { get; set; } = default!;
}
