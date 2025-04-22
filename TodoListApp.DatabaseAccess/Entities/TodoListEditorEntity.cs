namespace TodoListApp.DatabaseAccess.Entities;

/// <summary>
/// Represents an editor of a to-do list, linking a user to a to-do list they can edit.
/// </summary>
public class TodoListEditorEntity
{
    /// <summary>
    /// Gets or sets the identifier of the to-do list.
    /// </summary>
    public long TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who is an editor of the to-do list.
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// Gets or sets the to-do list associated with this editor.
    /// </summary>
    public virtual TodoListEntity TodoList { get; set; } = default!;
}
