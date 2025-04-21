using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TagsNavigationViewModel
{
    public IEnumerable<TodoTaskTagModel> Tags { get; set; } = default!;

    public PagingInfoModel PagingInfo { get; set; } = default!;

    public bool Loaded { get; set; }
}
