namespace TodoListApp.DatabaseAccess.Entities
{
    /// <summary>
    /// Represents a task in a to-do list with details such as title, description, due date, status, assignee, and related comments and tags.
    /// </summary>
    public class TodoTaskEntity : Entity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskEntity"/> class.
        /// </summary>
        public TodoTaskEntity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskEntity"/> class with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier for the task.</param>
        public TodoTaskEntity(long id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets or sets the title of the task.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// Gets or sets the description of the task.
        /// </summary>
        public string Description { get; set; } = default!;

        /// <summary>
        /// Gets or sets the date when the task was created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = default!;

        /// <summary>
        /// Gets or sets the due date of the task.
        /// </summary>
        public DateTime TaskDueDate { get; set; } = default!;

        /// <summary>
        /// Gets or sets the identifier of the task's status.
        /// </summary>
        public long StatusId { get; set; }

        /// <summary>
        /// Gets or sets the status associated with the task.
        /// </summary>
        public TodoTaskStatusEntity Status { get; set; } = default!;

        /// <summary>
        /// Gets or sets the identifier of the user assigned to the task, if any.
        /// </summary>
        public long? AssigneeId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the to-do list this task belongs to.
        /// </summary>
        public long TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the to-do list associated with this task.
        /// </summary>
        public TodoListEntity TodoList { get; set; } = default!;

        /// <summary>
        /// Gets the collection of tags associated with this task.
        /// </summary>
        public virtual ICollection<TodoTaskTagEntity> Tags { get; init; } = default!;

        /// <summary>
        /// Gets the collection of comments made on this task.
        /// </summary>
        public virtual ICollection<TodoTaskCommentEntity> Comments { get; init; } = default!;
    }
}
