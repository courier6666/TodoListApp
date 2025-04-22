namespace TodoListApp.WebApi.Models;

/// <summary>
/// Represents a model that associates a user with edit permissions for a specific to-do list.
/// </summary>
public class TodoListEditorModel
{
    /// <summary>
    /// Gets or sets the identifier of the to-do list that the user can edit.
    /// </summary>
    public long TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who is granted edit access to the to-do list.
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// Gets or sets the to-do list model associated with this editor relationship.
    /// </summary>
    public virtual TodoListModel TodoList { get; set; } = default!;
}
