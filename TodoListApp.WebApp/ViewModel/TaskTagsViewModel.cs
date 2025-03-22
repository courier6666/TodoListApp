using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TaskTagsViewModel
{
    public long TaskId { get; set; }

    public IEnumerable<TodoTaskTagModel> AssignedTags { get; set; } = default!;

    public IEnumerable<TodoTaskTagModel> UnassignedTags { get; set; } = default!;
}
