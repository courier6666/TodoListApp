using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel;

/// <summary>
/// View model for managing the editing of a to-do task comment, including the comment's details and action properties.
/// </summary>
public class TodoTaskCommentEditorViewModel
{
    /// <summary>
    /// Gets or sets the to-do task comment to be edited.
    /// </summary>
    public TodoTaskCommentModel Comment { get; set; } = default!;

    /// <summary>
    /// Gets or sets the action associated with the comment (e.g., Edit, Create).
    /// </summary>
    public string Action { get; set; } = default!;

    /// <summary>
    /// Gets or sets the title for the comment editor view.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Gets or sets the button action name for the comment editor (e.g., Save, Delete).
    /// </summary>
    public string ButtonActionName { get; set; } = default!;

    /// <summary>
    /// Gets or sets a value indicating whether all fields should be read-only.
    /// </summary>
    public bool AllReadonly { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the comment is being edited (as opposed to being created).
    /// </summary>
    public bool IsEdited { get; set; }
}
