namespace TodoListApp.WebApp.Models.Api
{
    /// <summary>
    /// Represents the status of a to-do task in the web API.
    /// </summary>
    public class TodoTaskStatusWebApiModel : ApiModel
    {
        /// <summary>
        /// Gets or sets the status of the to-do task.
        /// </summary>
        public string Status { get; set; } = default!;
    }
}
