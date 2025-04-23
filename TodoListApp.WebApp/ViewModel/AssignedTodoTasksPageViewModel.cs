using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for the page displaying assigned to-do tasks with pagination and filtering.
/// </summary>
public class AssignedTodoTasksPageViewModel
{
    /// <summary>
    /// Gets or sets the paged collection of to-do tasks.
    /// </summary>
    public IEnumerable<TodoTaskModel> PagedTodoTasks { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the current page.
    /// </summary>
    public PagingInfoModel PagingInfo { get; set; } = default!;

    /// <summary>
    /// Gets or sets the filter criteria for the to-do tasks.
    /// </summary>
    public TodoTaskFilter TodoTaskFilter { get; set; } = default!;
}
