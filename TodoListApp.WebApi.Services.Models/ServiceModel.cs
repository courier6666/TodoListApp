namespace TodoListApp.WebApi.Services.Models
{
    /// <summary>
    /// Represents a base model for all service-related entities.
    /// </summary>
    public abstract class ServiceModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public long Id { get; set; }
    }
}
