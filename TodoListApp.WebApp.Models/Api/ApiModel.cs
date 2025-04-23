namespace TodoListApp.WebApp.Models.Api
{
    /// <summary>
    /// Abstract base class representing an API model with an optional identifier.
    /// </summary>
    public abstract class ApiModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the model.
        /// </summary>
        public long? Id { get; set; }
    }
}
