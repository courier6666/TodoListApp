using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for displaying detailed information about a to-do task, including the task details, comments, and assignee.
/// </summary>
public class TodoTaskDetailViewModel
{
    /// <summary>
    /// Gets or sets the to-do task details.
    /// </summary>
    public TodoTaskModel Task { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the task's comments.
    /// </summary>
    public PagingInfoModel PagingInfoForComments { get; set; } = default!;

    /// <summary>
    /// Gets or sets the full name of the assignee for the to-do task.
    /// </summary>
    public string AssigneeFullName { get; set; } = default!;
}
