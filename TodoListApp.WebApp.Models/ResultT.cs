namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the result of an operation, including a value, status code, success status, and an optional error description.
    /// </summary>
    /// <typeparam name="T">The type of the value returned by the operation.</typeparam>
    public class Result<T> : Result
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Result{T}"/> class with the specified value, status code, success status, and optional error description.
        /// </summary>
        /// <param name="value">The value returned by the operation.</param>
        /// <param name="statusCode">The status code of the result.</param>
        /// <param name="isSuccess">Indicates whether the operation was successful.</param>
        /// <param name="errorDescription">An optional error description, if the operation failed.</param>
        public Result(T? value, int statusCode, bool isSuccess, string? errorDescription = null)
            : base(statusCode, isSuccess, errorDescription)
        {
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Result{T}"/> class.
        /// </summary>
        public Result()
        {
        }

        /// <summary>
        /// Gets or sets the value returned by the operation.
        /// </summary>
        public T? Value { get; set; } = default!;
    }
}
