using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for displaying a user's paginated to-do lists.
/// </summary>
public class TodoListsOfUserViewModel
{
    /// <summary>
    /// Gets or sets the collection of paginated to-do lists assigned to the user.
    /// </summary>
    public IEnumerable<TodoListModel> PagedTodoLists { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the user's to-do lists.
    /// </summary>
    public PagingInfoModel PagingInfo { get; set; } = default!;

    /// <summary>
    /// Gets or sets the user whose to-do lists are being displayed.
    /// </summary>
    public AppUserModel User { get; set; } = default!;
}
