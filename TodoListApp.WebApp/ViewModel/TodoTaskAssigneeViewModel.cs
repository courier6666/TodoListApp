using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for managing the assignee of a to-do task, including the task's assignee and available users.
/// </summary>
public class TodoTaskAssigneeViewModel
{
    /// <summary>
    /// Gets or sets the identifier of the to-do task.
    /// </summary>
    public long TaskId { get; set; }

    /// <summary>
    /// Gets or sets the user assigned to the to-do task.
    /// </summary>
    public AppUserModel? Assignee { get; set; }

    /// <summary>
    /// Gets or sets the collection of users available for assignment to the to-do task.
    /// </summary>
    public IEnumerable<AppUserModel> Users { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the users list.
    /// </summary>
    public PagingInfoModel PagingInfoUsers { get; set; } = default!;

    /// <summary>
    /// Gets or sets the username used for filtering or display purposes.
    /// </summary>
    public string UserName { get; set; } = default!;
}
