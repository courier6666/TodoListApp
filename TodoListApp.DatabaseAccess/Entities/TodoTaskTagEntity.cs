namespace TodoListApp.DatabaseAccess.Entities
{
    /// <summary>
    /// Represents a tag that can be associated with one or more to-do tasks.
    /// </summary>
    public class TodoTaskTagEntity : Entity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskTagEntity"/> class.
        /// </summary>
        public TodoTaskTagEntity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskTagEntity"/> class with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier for the tag.</param>
        public TodoTaskTagEntity(long id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets or sets the name of the tag.
        /// </summary>
        public string TagName { get; set; } = default!;

        /// <summary>
        /// Gets the collection of tasks associated with this tag.
        /// </summary>
        public virtual ICollection<TodoTaskEntity> Tasks { get; init; } = default!;
    }
}
