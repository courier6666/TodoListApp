using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoTaskDetailViewModel
{
    public TodoTaskModel Task { get; set; } = default!;

    public PagingInfoModel PagingInfoForComments { get; set; } = default!;

    public string AssigneeFullName { get; set; } = default!;
}
