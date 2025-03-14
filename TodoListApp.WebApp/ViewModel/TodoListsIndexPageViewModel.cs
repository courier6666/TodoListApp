using TodoListApp.Shared.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoListsIndexPageViewModel
{
    public PagingInfo<TodoListModel> PagedTodoLists { get; set; }
}
