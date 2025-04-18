using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoTaskAssigneeViewModel
{
    public long TaskId { get; set; }

    public AppUserModel? Assignee { get; set; }

    public IEnumerable<AppUserModel> Users { get; set; } = default!;

    public PagingInfoModel PagingInfoUsers { get; set; } = default!;

    public string UserName { get; set; } = default!;
}
