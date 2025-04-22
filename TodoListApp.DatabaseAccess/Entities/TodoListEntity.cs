namespace TodoListApp.DatabaseAccess.Entities;

/// <summary>
/// Represents a to-do list with a title, description, author, tasks, and editors.
/// </summary>
public class TodoListEntity : Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListEntity"/> class.
    /// </summary>
    public TodoListEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListEntity"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the to-do list.</param>
    public TodoListEntity(long id)
        : base(id)
    {
    }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    public string Description { get; set; } = default!;

    /// <summary>
    /// Gets or sets the identifier of the author who created the to-do list.
    /// </summary>
    public long AuthorId { get; set; }

    /// <summary>
    /// Gets the collection of tasks associated with the to-do list.
    /// </summary>
    public virtual ICollection<TodoTaskEntity> Tasks { get; init; } = default!;

    /// <summary>
    /// Gets the collection of editors who have access to edit the to-do list.
    /// </summary>
    public virtual ICollection<TodoListEditorEntity> Editors { get; init; } = default!;
}
