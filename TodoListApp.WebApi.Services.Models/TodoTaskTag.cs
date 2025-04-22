namespace TodoListApp.WebApi.Services.Models
{
    public class TodoTaskTag : ServiceModel
    {
        /// <summary>
        /// The name of the tag associated with the task (Not Started, In Progress, Completed).
        /// </summary>
        public string TagName { get; set; } = default!;

        /// <summary>
        /// A collection of tasks associated with this tag.
        /// </summary>
        public IEnumerable<TodoTask> Tasks { get; set; } = default!;
    }
}
