namespace TodoListApp.WebApp.Models.Api
{
    /// <summary>
    /// Represents a tag for a to-do task in the web API.
    /// </summary>
    public class TodoTaskTagWebApiModel : ApiModel
    {
        /// <summary>
        /// Gets or sets the name of the tag.
        /// </summary>
        public string TagName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the collection of to-do tasks associated with the tag.
        /// </summary>
        public IEnumerable<TodoTaskWebApiModel>? Tasks { get; set; } = default!;
    }
}
