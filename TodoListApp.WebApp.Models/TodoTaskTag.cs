namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents a tag associated with a to-do task.
    /// </summary>
    public class TodoTaskTag : ServiceModel
    {
        /// <summary>
        /// Gets or sets the name of the tag (e.g. "Database", "Design").
        /// </summary>
        public string TagName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the collection of tasks associated with this tag.
        /// </summary>
        public IEnumerable<TodoTask> Tasks { get; set; } = default!;
    }
}
