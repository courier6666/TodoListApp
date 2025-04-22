namespace TodoListApp.WebApp.Models.Api;
public class TodoListWebApiModel : ApiModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public long AuthorId { get; set; }

    public IEnumerable<TodoTaskWebApiModel>? Tasks { get; set; } = default!;

    public bool? IsAllowedToEdit { get; set; }
}
