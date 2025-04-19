using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoListEditorsViewModel
{
    public long TodoListId { get; set; }

    public string UserName { get; set; } = default!;

    public IEnumerable<AppUserModel> Editors { get; set; } = default!;

    public PagingInfoModel EditorsPagingInfo { get; set; } = default!;

    public IEnumerable<AppUserModel> Users { get; set; } = default!;

    public PagingInfoModel UsersPagingInfo { get; set; } = default!;
}
