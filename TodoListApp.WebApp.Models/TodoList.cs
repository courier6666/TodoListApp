namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents a to-do list with a title, description, associated tasks, and author information.
    /// </summary>
    public class TodoList : ServiceModel
    {
        /// <summary>
        /// Gets or sets the title of the to-do list.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// Gets or sets the description of the to-do list.
        /// </summary>
        public string Description { get; set; } = default!;

        /// <summary>
        /// Gets or sets the ID of the author who created the to-do list.
        /// </summary>
        public long AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the collection of tasks associated with the to-do list.
        /// </summary>
        public IEnumerable<TodoTask> Tasks { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the to-do list is allowed to be edited.
        /// </summary>
        public bool? IsAllowedToEdit { get; set; }
    }
}
