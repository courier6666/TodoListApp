using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for managing editors of a to-do list, including available users and pagination information.
/// </summary>
public class TodoListEditorsViewModel
{
    /// <summary>
    /// Gets or sets the identifier of the to-do list.
    /// </summary>
    public long TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the username used for filtering or display purposes.
    /// </summary>
    public string UserName { get; set; } = default!;

    /// <summary>
    /// Gets or sets the collection of users who are editors of the to-do list.
    /// </summary>
    public IEnumerable<AppUserModel> Editors { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the editors list.
    /// </summary>
    public PagingInfoModel EditorsPagingInfo { get; set; } = default!;

    /// <summary>
    /// Gets or sets the collection of all users available for assignment as editors.
    /// </summary>
    public IEnumerable<AppUserModel> Users { get; set; } = default!;

    /// <summary>
    /// Gets or sets the pagination information for the users list.
    /// </summary>
    public PagingInfoModel UsersPagingInfo { get; set; } = default!;
}
