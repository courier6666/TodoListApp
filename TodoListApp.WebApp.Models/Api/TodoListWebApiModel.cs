namespace TodoListApp.WebApp.Models.Api
{
    /// <summary>
    /// Represents a model for a to-do List in the web API.
    /// </summary>
    public class TodoListWebApiModel : ApiModel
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
        /// Gets or sets the identifier of the author of the to-do list.
        /// </summary>
        public long AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the collection of tasks associated with the to-do list.
        /// </summary>
        public IEnumerable<TodoTaskWebApiModel>? Tasks { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the current user is allowed to edit the to-do list.
        /// </summary>
        public bool? IsAllowedToEdit { get; set; }
    }
}
