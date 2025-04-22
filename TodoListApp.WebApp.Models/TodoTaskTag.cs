namespace TodoListApp.WebApp.Models;
public class TodoTaskTag : ServiceModel
{
    public string TagName { get; set; } = default!;

    public IEnumerable<TodoTask> Tasks { get; set; } = default!;
}
