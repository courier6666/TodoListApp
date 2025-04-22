using TodoListApp.SharedFeatures.Models;

namespace TodoListApp.SharedFeatures.Factories
{
    /// <summary>
    /// Factory class for creating instances of <see cref="ApiResponse{T}"/>.
    /// </summary>
    public static class ApiResponseFactory
    {
        /// <summary>
        /// Creates a successful <see cref="ApiResponse{T}"/> instance with the provided data.
        /// </summary>
        /// <typeparam name="T">The type of the data.</typeparam>
        /// <param name="data">The data to include in the response.</param>
        /// <returns>A successful <see cref="ApiResponse{T}"/> instance.</returns>
        public static ApiResponse<T> SuccessResponse<T>(T data) =>
            new ApiResponse<T> { Success = true, Data = data };

        /// <summary>
        /// Creates an error <see cref="ApiResponse{T}"/> instance with the provided error message and optional error details.
        /// </summary>
        /// <typeparam name="T">The type of the data.</typeparam>
        /// <param name="errorMessage">The error message to include in the response.</param>
        /// <param name="errors">Optional list of additional error details.</param>
        /// <returns>An error <see cref="ApiResponse{T}"/> instance.</returns>
        public static ApiResponse<T> ErrorResponse<T>(string errorMessage, IEnumerable<string>? errors = null) =>
            new ApiResponse<T> { Success = false, ErrorMessage = errorMessage, Errors = errors };
    }
}
