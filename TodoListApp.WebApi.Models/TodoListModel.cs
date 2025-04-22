using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

/// <summary>
/// Represents a to-do list along with its associated tasks and editors.
/// </summary>
public class TodoListModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    [MaxLength(200)]
    [Required]
    public string Title { get; set; } = default!;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    [MaxLength(2048)]
    [Required]
    public string Description { get; set; } = default!;

    /// <summary>
    /// Gets or sets the ID of the user who created the to-do list.
    /// </summary>
    public long AuthorId { get; set; }

    /// <summary>
    /// Gets or sets the collection of tasks associated with the to-do list.
    /// </summary>
    public IEnumerable<TodoTaskModel>? Tasks { get; set; } = default!;

    /// <summary>
    /// Gets or sets the collection of editors who are allowed to modify the to-do list.
    /// </summary>
    public IEnumerable<TodoListEditorModel>? Editors { get; set; } = default!;

    /// <summary>
    /// Gets or sets a value indicating whether the current user is allowed to edit this to-do list.
    /// This value is typically computed and not persisted.
    /// </summary>
    public bool? IsAllowedToEdit { get; set; } = default!;
}
