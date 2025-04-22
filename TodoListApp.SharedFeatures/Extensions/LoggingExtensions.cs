using Microsoft.Extensions.Logging;

namespace TodoListApp.SharedFeatures.Extensions
{
    /// <summary>
    /// Provides extension methods for logging common application events.
    /// </summary>
    public static class LoggingExtensions
    {
        private static readonly Action<ILogger, string, Exception?> RequestHandledSuccessfully =
            LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(1, nameof(RequestHandledSuccessfully)),
                "Request handled successfully at '{Route}'.");

        private static readonly Action<ILogger, string, Exception?> ValidationFailed =
            LoggerMessage.Define<string>(
                LogLevel.Warning,
                new EventId(2, nameof(ValidationFailed)),
                "Validation failed: {Errors}");

        private static readonly Action<ILogger, string, Exception?> Warning =
            LoggerMessage.Define<string>(
                LogLevel.Warning,
                new EventId(2, nameof(Warning)),
                "Warning: {Message}");

        private static readonly Action<ILogger, string, Exception?> ErrorOccurred =
            LoggerMessage.Define<string>(
                LogLevel.Error,
                new EventId(3, nameof(ErrorOccurred)),
                "An error occurred: {Message}");

        private static readonly Action<ILogger, string, Exception?> GeneralInfo =
            LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(5, nameof(GeneralInfo)),
                "{Message}");

        /// <summary>
        /// Logs general information.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The message to log.</param>
        public static void LogGeneralInfo(this ILogger logger, string message)
        {
            GeneralInfo(logger, message, null);
        }

        /// <summary>
        /// Logs the successful handling of a request.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="route">The route of the handled request.</param>
        public static void LogRequestHandledSuccessfully(this ILogger logger, string route)
        {
            RequestHandledSuccessfully(logger, route, null);
        }

        /// <summary>
        /// Logs validation failures.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="errors">The validation errors.</param>
        public static void LogValidationFailed(this ILogger logger, string errors)
        {
            ValidationFailed(logger, errors, null);
        }

        /// <summary>
        /// Logs an error message with an exception.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The error message.</param>
        /// <param name="ex">The exception associated with the error.</param>
        public static void LogErrorOccurred(this ILogger logger, string message, Exception ex)
        {
            ErrorOccurred(logger, message, ex);
        }

        /// <summary>
        /// Logs an error message.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The error message.</param>
        public static void LogErrorOccurred(this ILogger logger, string message)
        {
            ErrorOccurred(logger, message, null);
        }

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="message">The warning message.</param>
        public static void LogWarningDelegate(this ILogger logger, string message)
        {
            Warning(logger, message, null);
        }
    }
}
