namespace TodoListApp.DatabaseAccess.Entities;

/// <summary>
/// Represents the status of a to-do task (Not Started, In Progress, Completed).
/// </summary>
public class TodoTaskStatusEntity : Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskStatusEntity"/> class.
    /// </summary>
    public TodoTaskStatusEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskStatusEntity"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the task status.</param>
    public TodoTaskStatusEntity(long id)
        : base(id)
    {
    }

    /// <summary>
    /// Gets or sets the name of the status.
    /// </summary>
    public string StatusName { get; set; } = default!;
}
