using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for displaying a paginated list of to-do lists.
/// </summary>
public class TodoListsIndexPageViewModel
{
    /// <summary>
    /// Gets or sets the collection of paginated to-do lists to be displayed.
    /// </summary>
    public IEnumerable<TodoListModel> PagedTodoLists { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the to-do lists.
    /// </summary>
    public PagingInfoModel PagingInfo { get; set; } = default!;
}
