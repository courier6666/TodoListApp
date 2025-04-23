using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for navigating to-do task tags with pagination.
/// </summary>
public class TagsNavigationViewModel
{
    /// <summary>
    /// Gets or sets the collection of to-do task tags.
    /// </summary>
    public IEnumerable<TodoTaskTagModel> Tags { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the tag list.
    /// </summary>
    public PagingInfoModel PagingInfo { get; set; } = default!;

    /// <summary>
    /// Gets or sets a value indicating whether the tags have been loaded.
    /// </summary>
    public bool Loaded { get; set; }
}
