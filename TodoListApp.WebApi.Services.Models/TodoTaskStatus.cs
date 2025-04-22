namespace TodoListApp.WebApi.Services.Models
{
    public class TodoTaskStatus : ServiceModel
    {
        /// <summary>
        /// The status of the task. This represents the current state of the task (e.g., "Pending", "In Progress", "Completed").
        /// </summary>
        public string Status { get; set; } = default!;
    }
}
