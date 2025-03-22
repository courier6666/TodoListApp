using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel;

public class TodoTaskTagEditorViewModel
{
    public TodoTaskTagModel TodoTaskTag { get; set; } = default!;

    public string Action { get; set; } = default!;

    public string Title { get; set; } = default!;

    public string ButtonActionName { get; set; } = default!;

    public bool AllReadonly { get; set; }

    public long? TaskId { get; set; } = default!;
}
