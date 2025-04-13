namespace TodoListApp.WebApi.Services.Models
{
    public class TodoListEditor
    {
        public long TodoListId { get; set; }

        public long UserId { get; set; }

        public virtual TodoList TodoList { get; set; } = default!;
    }
}
