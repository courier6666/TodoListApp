namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents a comment associated with a specific to-do task, including the content, creation date, and author.
    /// </summary>
    public class TodoTaskComment : ServiceModel
    {
        /// <summary>
        /// Gets or sets the content of the comment.
        /// </summary>
        public string Content { get; set; } = default!;

        /// <summary>
        /// Gets or sets the date and time when the comment was created.
        /// </summary>
        public DateTime? CreatedAt { get; set; } = default!;

        /// <summary>
        /// Gets or sets the ID of the task to which the comment is related.
        /// </summary>
        public long TaskId { get; set; }

        /// <summary>
        /// Gets or sets the task to which the comment is associated.
        /// </summary>
        public TodoTask Task { get; set; } = default!;

        /// <summary>
        /// Gets or sets the ID of the author of the comment.
        /// </summary>
        public long AuthorId { get; set; }
    }
}
