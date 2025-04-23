using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model representing the details of a to-do list along with pagination info for its tasks.
/// </summary>
public class TodoListDetailViewModel
{
    /// <summary>
    /// Gets or sets the to-do list details.
    /// </summary>
    public TodoListModel TodoList { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the tasks in the to-do list.
    /// </summary>
    public PagingInfoModel PagingInfoForTasks { get; set; } = default!;
}
