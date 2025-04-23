namespace TodoListApp.WebApp.Models.Api
{
    /// <summary>
    /// Represents a to-do task in the web API.
    /// </summary>
    public class TodoTaskWebApiModel : ApiModel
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
        /// Gets or sets the date the to-do task was created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = default!;

        /// <summary>
        /// Gets or sets the due date for the to-do task.
        /// </summary>
        public DateTime TaskDueDate { get; set; } = default!;

        /// <summary>
        /// Gets or sets the identifier of the status of the to-do task.
        /// </summary>
        public long StatusId { get; set; }

        /// <summary>
        /// Gets or sets the status of the to-do task.
        /// </summary>
        public TodoTaskStatusWebApiModel? Status { get; set; } = default!;

        /// <summary>
        /// Gets or sets the identifier of the user assigned to the to-do task.
        /// </summary>
        public long? AssigneeId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the to-do list that the task belongs to.
        /// </summary>
        public long TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the to-do list that the task belongs to.
        /// </summary>
        public TodoListWebApiModel? TodoList { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the to-do task is overdue.
        /// </summary>
        public bool IsOverDue { get; set; }

        /// <summary>
        /// Gets or sets the collection of tags associated with the to-do task.
        /// </summary>
        public IEnumerable<TodoTaskTagWebApiModel>? Tags { get; set; } = default!;

        /// <summary>
        /// Gets or sets the collection of comments associated with the to-do task.
        /// </summary>
        public IEnumerable<TodoTaskCommentWebApiModel>? Comments { get; set; } = default!;
    }
}
