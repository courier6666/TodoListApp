using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoTaskDetailViewModel
{
    public TodoTaskModel Task { get; set; }

    public PagingInfoModel PagingInfoForComments { get; set; }
}
