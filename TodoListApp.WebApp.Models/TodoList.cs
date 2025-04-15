namespace TodoListApp.WebApp.Models;
public class TodoList : ServiceModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public long AuthorId { get; set; }

    public ICollection<TodoTask> Tasks { get; set; } = default!;

    public bool? IsAllowedToEdit { get; set; }
}
