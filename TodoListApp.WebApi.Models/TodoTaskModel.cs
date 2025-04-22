using System.ComponentModel.DataAnnotations;
using TodoListApp.SharedFeatures.Validation.Attributes;

namespace TodoListApp.WebApi.Models;

/// <summary>
/// Represents a task item within a to-do list.
/// </summary>
[DueDateGreaterOrEqualThanCreatedDate(nameof(CreatedDate), nameof(TaskDueDate))]
public class TodoTaskModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the task.
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = default!;

    /// <summary>
    /// Gets or sets the detailed description of the task.
    /// </summary>
    [Required]
    [MaxLength(2048)]
    public string Description { get; set; } = default!;

    /// <summary>
    /// Gets or sets the date when the task was created.
    /// </summary>
    [Required]
    public DateTime CreatedDate { get; set; } = default!;

    /// <summary>
    /// Gets or sets the due date for completing the task.
    /// </summary>
    [Required]
    public DateTime TaskDueDate { get; set; } = default!;

    /// <summary>
    /// Gets or sets the ID of the task's status.
    /// </summary>
    [Required]
    public long StatusId { get; set; }

    /// <summary>
    /// Gets or sets the status object associated with the task.
    /// </summary>
    public TodoTaskStatusModel? Status { get; set; }

    /// <summary>
    /// Gets or sets the ID of the user assigned to the task.
    /// </summary>
    public long? AssigneeId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the to-do list this task belongs to.
    /// </summary>
    [Required]
    public long TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the to-do list that this task belongs to.
    /// </summary>
    public TodoListModel? TodoList { get; set; } = default!;

    /// <summary>
    /// Gets or sets a value indicating whether the task is overdue.
    /// </summary>
    public bool IsOverDue { get; set; }

    /// <summary>
    /// Gets or sets the collection of tags associated with the task.
    /// </summary>
    public ICollection<TodoTaskTagModel>? Tags { get; set; } = default!;

    /// <summary>
    /// Gets or sets the collection of comments associated with the task.
    /// </summary>
    public ICollection<TodoTaskCommentModel>? Comments { get; set; } = default!;
}
