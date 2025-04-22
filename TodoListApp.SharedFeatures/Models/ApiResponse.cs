namespace TodoListApp.SharedFeatures.Models
{
    /// <summary>
    /// Represents a response returned from an API endpoint, indicating success or failure.
    /// </summary>
    public class ApiResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether the response was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets an optional error message if the response was not successful.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets an optional collection of error details if the response was not successful.
        /// </summary>
        public IEnumerable<string>? Errors { get; set; }

        /// <summary>
        /// Creates a successful <see cref="ApiResponse"/> instance.
        /// </summary>
        /// <returns>A successful <see cref="ApiResponse"/> instance.</returns>
        public static ApiResponse SuccessResponse() => new ApiResponse { Success = true };

        /// <summary>
        /// Creates an error <see cref="ApiResponse"/> instance with the provided error message and optional error details.
        /// </summary>
        /// <param name="errorMessage">The error message to include in the response.</param>
        /// <param name="errors">Optional list of additional error details.</param>
        /// <returns>An error <see cref="ApiResponse"/> instance.</returns>
        public static ApiResponse ErrorResponse(string errorMessage, IEnumerable<string>? errors = null) =>
            new ApiResponse { Success = false, ErrorMessage = errorMessage, Errors = errors };
    }
}
