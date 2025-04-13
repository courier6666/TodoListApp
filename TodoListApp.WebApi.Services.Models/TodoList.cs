namespace TodoListApp.WebApi.Services.Models;
public class TodoList : ServiceModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public long AuthorId { get; set; }

    public virtual ICollection<TodoTask> Tasks { get; set; } = default!;

    public virtual ICollection<TodoListEditor> Editors { get; set; } = default!;

    public bool? IsAllowedToEdit { get; set; } = default!;
}
