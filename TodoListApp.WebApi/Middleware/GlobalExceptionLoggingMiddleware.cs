using TodoListApp.SharedFeatures.Extensions;

namespace TodoListApp.WebApi.Middleware
{
    /// <summary>
    /// Middleware to log exceptions globally during application execution.
    /// </summary>
    public class GlobalExceptionLoggingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<GlobalExceptionLoggingMiddleware> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalExceptionLoggingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next request delegate in the pipeline.</param>
        /// <param name="logger">The logger for logging errors.</param>
        public GlobalExceptionLoggingMiddleware(RequestDelegate next, ILogger<GlobalExceptionLoggingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        /// <summary>
        /// Invokes the middleware to log exceptions during the request processing.
        /// </summary>
        /// <param name="context">The HTTP context for the request.</param>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await this.next(context);
            }
            catch (Exception ex)
            {
                this.logger.LogErrorOccurred("An unhandled exception occurred during the request processing.", ex);

                throw;
            }
        }
    }
}
