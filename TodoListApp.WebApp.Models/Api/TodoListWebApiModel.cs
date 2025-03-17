namespace TodoListApp.WebApp.Models.Api;
public class TodoListWebApiModel : ApiModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public ICollection<TodoTaskWebApiModel>? Tasks { get; set; } = default!;
}
