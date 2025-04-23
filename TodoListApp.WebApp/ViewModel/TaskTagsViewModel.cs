using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model representing the tags assigned and unassigned to a specific to-do task.
/// </summary>
public class TaskTagsViewModel
{
    /// <summary>
    /// Gets or sets the identifier of the to-do task.
    /// </summary>
    public long TaskId { get; set; }

    /// <summary>
    /// Gets or sets the collection of tags that are assigned to the to-do task.
    /// </summary>
    public IEnumerable<TodoTaskTagModel> AssignedTags { get; set; } = default!;

    /// <summary>
    /// Gets or sets the collection of tags that are not assigned to the to-do task.
    /// </summary>
    public IEnumerable<TodoTaskTagModel> UnassignedTags { get; set; } = default!;
}
