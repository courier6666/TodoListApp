using TodoListApp.Shared.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoListsIndexPageViewModel
{
    public IEnumerable<TodoListModel> PagedTodoLists { get; set; }

    public PagingInfoModel PagingInfo { get; set; }
}
