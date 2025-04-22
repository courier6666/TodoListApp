using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

/// <summary>
/// Represents a status that can be assigned to a to-do task (e.g., Pending, In Progress, Completed).
/// </summary>
public class TodoTaskStatusModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the task status.
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// Gets or sets the name or label of the status.
    /// </summary>
    [Required]
    [MaxLength(64)]
    public string Status { get; set; } = default!;
}
