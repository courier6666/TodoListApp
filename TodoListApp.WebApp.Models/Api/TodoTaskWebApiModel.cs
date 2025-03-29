namespace TodoListApp.WebApp.Models.Api;
public class TodoTaskWebApiModel : ApiModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public DateTime CreatedDate { get; set; } = default!;

    public DateTime TaskDueDate { get; set; } = default!;

    public long StatusId { get; set; }

    public TodoTaskStatusWebApiModel? Status { get; set; } = default!;

    public long? AssigneeId { get; set; }

    public long TodoListId { get; set; }

    public TodoListWebApiModel? TodoList { get; set; } = default!;

    public bool IsOverDue { get; set; }

    public ICollection<TodoTaskTagWebApiModel>? Tags { get; set; } = default!;

    public ICollection<TodoTaskCommentWebApiModel>? Comments { get; set; } = default!;
}
