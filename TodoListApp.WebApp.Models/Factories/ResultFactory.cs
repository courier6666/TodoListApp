namespace TodoListApp.WebApp.Models.Factories
{
    /// <summary>
    /// A factory class for creating instances of <see cref="Result{TResult}"/>.
    /// </summary>
    public static class ResultFactory
    {
        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <typeparam name="TResult">The type of the result value.</typeparam>
        /// <param name="value">The value to be returned in the result.</param>
        /// <param name="statusCode">The HTTP status code associated with the result.</param>
        /// <returns>A <see cref="Result{TResult}"/> representing a successful operation.</returns>
        public static Result<TResult> Success<TResult>(TResult value, int statusCode)
        {
            return new Result<TResult>(value, statusCode, true, null);
        }

        /// <summary>
        /// Creates a failed result.
        /// </summary>
        /// <typeparam name="TResult">The type of the result value (which will be <c>default!</c> in case of failure).</typeparam>
        /// <param name="statusCode">The HTTP status code associated with the error.</param>
        /// <param name="errorDescription">A description of the error that occurred.</param>
        /// <returns>A <see cref="Result{TResult}"/> representing a failed operation.</returns>
        public static Result<TResult> Failure<TResult>(int statusCode, string errorDescription)
        {
            return new Result<TResult>(default!, statusCode, false, errorDescription);
        }
    }
}
