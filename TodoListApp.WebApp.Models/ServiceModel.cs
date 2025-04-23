namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents a base model for services, providing an identifier for the derived models.
    /// </summary>
    public abstract class ServiceModel
    {
        /// <summary>
        /// Gets or sets the identifier of the service model.
        /// </summary>
        public long Id { get; set; }
    }
}
