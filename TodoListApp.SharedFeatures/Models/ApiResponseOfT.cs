namespace TodoListApp.SharedFeatures.Models
{
    /// <summary>
    /// Represents a response returned from an API endpoint, including data or error information.
    /// </summary>
    /// <typeparam name="T">The type of data included in the response if successful.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Gets or sets a value indicating whether the response was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the data of the response if successful.
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Gets or sets an optional error message if the response was not successful.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets an optional collection of error details if the response was not successful.
        /// </summary>
        public IEnumerable<string>? Errors { get; set; }
    }
}
