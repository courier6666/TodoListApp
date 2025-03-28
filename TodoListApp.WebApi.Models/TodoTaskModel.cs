using System.ComponentModel.DataAnnotations;
using TodoListApp.SharedFeatures.Validation.Attributes;

namespace TodoListApp.WebApi.Models;

[DueDateGreaterOrEqualThanCreatedDate(nameof(CreatedDate), nameof(TaskDueDate))]
public class TodoTaskModel
{
    public long? Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = default!;

    [Required]
    [MaxLength(2048)]
    public string Description { get; set; } = default!;

    [Required]
    public DateTime CreatedDate { get; set; } = default!;

    [Required]
    public DateTime TaskDueDate { get; set; } = default!;

    [Required]
    public long StatusId { get; set; }

    public TodoTaskStatusModel? Status { get; set; }

    public long? AssigneeId { get; set; }

    [Required]
    public long TodoListId { get; set; }

    public TodoListModel? TodoList { get; set; } = default!;

    public bool IsOverDue { get; set; }

    public ICollection<TodoTaskTagModel>? Tags { get; set; } = default!;

    public ICollection<TodoTaskCommentModel>? Comments { get; set; } = default!;
}
