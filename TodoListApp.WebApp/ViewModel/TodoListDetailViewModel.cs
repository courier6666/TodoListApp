using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoListDetailViewModel
{
    public TodoListModel TodoList { get; set; } = default!;

    public PagingInfoModel PagingInfoForTasks { get; set; } = default!;
}
