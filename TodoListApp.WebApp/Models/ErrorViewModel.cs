namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the model for error information displayed to the user.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the request that caused the error.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the request ID should be displayed.
        /// Returns <c>true</c> if the request ID is not null or empty; otherwise, <c>false</c>.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
    }
}
