using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel
{
    public class TodoListEditorViewModel
    {
        public TodoListModel TodoList { get; set; }

        public string Action { get; set; } = default!;

        public string Title { get; set; } = default!;

        public string ButtonActionName { get; set; } = default!;

        public bool AllReadonly { get; set; } = false;
    }

}
