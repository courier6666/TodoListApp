using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

/// <summary>
/// Represents a comment made on a task within a to-do list.
/// </summary>
public class TodoTaskCommentModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the comment.
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// Gets or sets the content of the comment.
    /// </summary>
    [Required]
    [MaxLength(1024)]
    public string Content { get; set; } = default!;

    /// <summary>
    /// Gets or sets the timestamp when the comment was created.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the ID of the task this comment is associated with.
    /// </summary>
    [Required]
    public long TaskId { get; set; }

    /// <summary>
    /// Gets or sets the task that this comment is associated with.
    /// </summary>
    public TodoTaskModel? Task { get; set; }

    /// <summary>
    /// Gets or sets the ID of the user who authored the comment.
    /// </summary>
    public long AuthorId { get; set; }
}
