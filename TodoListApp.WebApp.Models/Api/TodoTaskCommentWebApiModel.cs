using System;

namespace TodoListApp.WebApp.Models.Api
{
    /// <summary>
    /// Represents a comment on a to-do task in the web API.
    /// </summary>
    public class TodoTaskCommentWebApiModel : ApiModel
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
        /// Gets or sets the identifier of the task to which the comment belongs.
        /// </summary>
        public long TaskId { get; set; }

        /// <summary>
        /// Gets or sets the task that the comment is associated with.
        /// </summary>
        public TodoTaskWebApiModel Task { get; set; } = default!;

        /// <summary>
        /// Gets or sets the identifier of the author of the comment.
        /// </summary>
        public long AuthorId { get; set; }
    }
}
