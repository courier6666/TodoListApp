namespace TodoListApp.WebApi.Services.Models
{
    public class TodoList : ServiceModel
    {
        /// <summary>
        /// The title of the to-do list.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// The description of the to-do list.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// The ID of the author who created the to-do list.
        /// </summary>
        public long AuthorId { get; set; }

        /// <summary>
        /// The list of tasks associated with this to-do list.
        /// </summary>
        public virtual IEnumerable<TodoTask> Tasks { get; set; } = default!;

        /// <summary>
        /// The list of editors for the to-do list.
        /// </summary>
        public virtual IEnumerable<TodoListEditor> Editors { get; set; } = default!;

        /// <summary>
        /// A flag indicating if the current user is allowed to edit the to-do list.
        /// </summary>
        public bool? IsAllowedToEdit { get; set; }
    }
}
