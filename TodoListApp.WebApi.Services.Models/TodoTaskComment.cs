namespace TodoListApp.WebApi.Services.Models
{
    public class TodoTaskComment : ServiceModel
    {
        /// <summary>
        /// The content of the comment. This represents the text or message left by the comment author.
        /// </summary>
        public string Content { get; set; } = default!;

        /// <summary>
        /// The date and time when the comment was created. This is nullable because it might not be set immediately.
        /// </summary>
        public DateTime? CreatedAt { get; set; } = default!;

        /// <summary>
        /// The ID of the task this comment belongs to. This links the comment to a specific task.
        /// </summary>
        public long TaskId { get; set; }

        /// <summary>
        /// The Task entity related to this comment. This is a navigation property to the TodoTask entity.
        /// </summary>
        public TodoTask Task { get; set; } = default!;

        /// <summary>
        /// The ID of the user who authored the comment. This represents the person who left the comment.
        /// </summary>
        public long AuthorId { get; set; }
    }
}
