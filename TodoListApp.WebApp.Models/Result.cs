namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the result of an operation, including status code, success status, and an optional error description.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Result"/> class with the specified status code, success status, and optional error description.
        /// </summary>
        /// <param name="statusCode">The status code of the result.</param>
        /// <param name="isSuccess">Indicates whether the operation was successful.</param>
        /// <param name="errorDescription">An optional error description, if the operation failed.</param>
        public Result(int statusCode, bool isSuccess, string? errorDescription = null)
        {
            this.StatusCode = statusCode;
            this.IsSuccess = isSuccess;
            this.ErrorDescription = errorDescription;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Result"/> class.
        /// </summary>
        public Result()
        {
        }

        /// <summary>
        /// Gets or sets the status code associated with the result.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the operation was successful.
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the error description, if the operation failed.
        /// </summary>
        public string? ErrorDescription { get; set; } = default!;

        /// <summary>
        /// Gets a value indicating whether the result represents a failure.
        /// </summary>
        public bool Failed => !this.IsSuccess;

        /// <summary>
        /// Creates a successful result with the specified status code.
        /// </summary>
        /// <param name="statusCode">The status code of the result.</param>
        /// <returns>A <see cref="Result"/> representing a successful operation.</returns>
        public static Result Success(int statusCode)
        {
            return new Result(statusCode, true, null);
        }

        /// <summary>
        /// Creates a failed result with the specified status code and error description.
        /// </summary>
        /// <param name="statusCode">The status code of the result.</param>
        /// <param name="errorDescription">A description of the error that occurred.</param>
        /// <returns>A <see cref="Result"/> representing a failed operation.</returns>
        public static Result Failure(int statusCode, string errorDescription)
        {
            return new Result(statusCode, false, errorDescription);
        }
    }
}
