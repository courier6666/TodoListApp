namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents a task in a to-do list with details such as title, description, status, due date, assignee, tags, and comments.
    /// </summary>
    public class TodoTask : ServiceModel
    {
        /// <summary>
        /// Gets or sets the title of the to-do task.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// Gets or sets the description of the to-do task.
        /// </summary>
        public string Description { get; set; } = default!;

        /// <summary>
        /// Gets or sets the date when the to-do task was created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = default!;

        /// <summary>
        /// Gets or sets the due date for the to-do task.
        /// </summary>
        public DateTime TaskDueDate { get; set; } = default!;

        /// <summary>
        /// Gets or sets the ID of the status associated with the to-do task.
        /// </summary>
        public long StatusId { get; set; }

        /// <summary>
        /// Gets or sets the status of the to-do task.
        /// </summary>
        public TodoTaskStatus Status { get; set; } = default!;

        /// <summary>
        /// Gets or sets the ID of the assignee responsible for the to-do task.
        /// </summary>
        public long? AssigneeId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the to-do list to which the task belongs.
        /// </summary>
        public long TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the to-do list that contains the task.
        /// </summary>
        public TodoList TodoList { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the to-do task is overdue.
        /// </summary>
        public bool IsOverDue { get; set; }

        /// <summary>
        /// Gets or sets the collection of tags associated with the to-do task.
        /// </summary>
        public IEnumerable<TodoTaskTag> Tags { get; set; } = default!;

        /// <summary>
        /// Gets or sets the collection of comments associated with the to-do task.
        /// </summary>
        public IEnumerable<TodoTaskComment> Comments { get; set; } = default!;
    }
}
