using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel
{
    public class TodoTaskEditorViewModel
    {
        public TodoTaskModel TodoTask { get; set; } = default!;

        public string Action { get; set; } = default!;

        public string Title { get; set; } = default!;

        public string ButtonActionName { get; set; } = default!;

        public bool AllReadonly { get; set; }

        public bool IsCreatedFromTodoListPage { get; set; }

        public string ReturnUrl { get; set; } = "/";
    }
}
