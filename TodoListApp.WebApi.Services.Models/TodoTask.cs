namespace TodoListApp.WebApi.Services.Models
{
    public class TodoTask : ServiceModel
    {
        /// <summary>
        /// The title of the task, representing a brief summary of the task.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// The description of the task, providing a detailed explanation of the task.
        /// </summary>
        public string Description { get; set; } = default!;

        /// <summary>
        /// The date and time when the task was created. Defaults to the current UTC time.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The due date for the task, indicating when the task is expected to be completed.
        /// Defaults to the current UTC time.
        /// </summary>
        public DateTime TaskDueDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The ID of the status assigned to the task. This represents the current state of the task.
        /// </summary>
        public long StatusId { get; set; }

        /// <summary>
        /// The status of the task, representing the current stage or state of the task.
        /// This property is related to the StatusId.
        /// </summary>
        public TodoTaskStatus Status { get; set; } = default!;

        /// <summary>
        /// The ID of the user assigned to the task. Can be null if the task is not assigned to anyone.
        /// </summary>
        public long? AssigneeId { get; set; }

        /// <summary>
        /// The ID of the TodoList that this task belongs to, linking the task to a specific TodoList.
        /// </summary>
        public long TodoListId { get; set; }

        /// <summary>
        /// The TodoList to which this task belongs. This property represents the navigation to the related TodoList entity.
        /// </summary>
        public TodoList TodoList { get; set; } = default!;

        /// <summary>
        /// A flag indicating whether the task is overdue. If true, the task's due date has passed without completion.
        /// </summary>
        public bool IsOverDue { get; set; }

        /// <summary>
        /// The tags associated with the task. Tags are used to categorize and label tasks.
        /// </summary>
        public IEnumerable<TodoTaskTag> Tags { get; set; } = default!;

        /// <summary>
        /// The comments associated with the task. These comments provide additional information or feedback about the task.
        /// </summary>
        public IEnumerable<TodoTaskComment> Comments { get; set; } = default!;
    }
}
