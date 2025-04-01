using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TagsNavigationViewModel
{
    public IEnumerable<TodoTaskTagModel> Tags { get; set; }

    public PagingInfoModel PagingInfo { get; set; }

    public bool Loaded { get; set; }
}
