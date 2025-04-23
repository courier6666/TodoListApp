namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the status of a to-do task.
    /// </summary>
    public class TodoTaskStatus : ServiceModel
    {
        /// <summary>
        /// Gets or sets the status name of the to-do task (Not Started, In Progress, Completed).
        /// </summary>
        public string Status { get; set; } = default!;
    }
}
