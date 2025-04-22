namespace TodoListApp.WebApi.Services.Models
{
    public class TodoListEditor
    {
        /// <summary>
        /// The ID of the associated TodoList.
        /// </summary>
        public long TodoListId { get; set; }

        /// <summary>
        /// The ID of the user who is an editor for the TodoList.
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// The TodoList associated with this editor.
        /// </summary>
        public virtual TodoList TodoList { get; set; } = null!;
    }
}
