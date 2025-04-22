namespace TodoListApp.DatabaseAccess.Entities;

/// <summary>
/// Represents a comment made on a to-do task.
/// </summary>
public class TodoTaskCommentEntity : Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskCommentEntity"/> class.
    /// Sets the creation timestamp to the current date and time.
    /// </summary>
    public TodoTaskCommentEntity()
    {
        this.CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskCommentEntity"/> class with the specified identifier.
    /// Sets the creation timestamp to the current date and time.
    /// </summary>
    /// <param name="id">The unique identifier for the comment.</param>
    public TodoTaskCommentEntity(long id)
        : base(id)
    {
        this.CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// Gets or sets the content of the comment.
    /// </summary>
    public string Content { get; set; } = default!;

    /// <summary>
    /// Gets or sets the timestamp when the comment was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the task to which this comment belongs.
    /// </summary>
    public long TaskId { get; set; }

    /// <summary>
    /// Gets or sets the task associated with the comment.
    /// </summary>
    public TodoTaskEntity Task { get; set; } = default!;

    /// <summary>
    /// Gets or sets the identifier of the author who wrote the comment.
    /// </summary>
    public long AuthorId { get; set; }
}
