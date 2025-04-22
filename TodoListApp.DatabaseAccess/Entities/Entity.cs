namespace TodoListApp.DatabaseAccess.Entities
{
    /// <summary>
    /// Represents the base entity class with a unique identifier.
    /// </summary>
    public abstract class Entity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Entity"/> class with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier for the entity. Defaults to 0.</param>
        protected Entity(long id = 0)
        {
            this.Id = id;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the entity.
        /// </summary>
        public long Id { get; set; }
    }
}
