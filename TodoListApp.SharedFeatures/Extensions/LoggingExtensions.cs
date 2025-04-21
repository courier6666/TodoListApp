using System.Globalization;
using Microsoft.Extensions.Logging;

namespace TodoListApp.SharedFeatures.Extensions;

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

    public static void LogGeneralInfo(this ILogger logger, string message)
    {
        GeneralInfo(logger, message, null);
    }

    public static void LogRequestHandledSuccessfully(this ILogger logger, string route)
    {
        RequestHandledSuccessfully(logger, route, null);
    }

    public static void LogValidationFailed(this ILogger logger, string errors)
    {
        ValidationFailed(logger, errors, null);
    }

    public static void LogErrorOccurred(this ILogger logger, string message, Exception ex)
    {
        ErrorOccurred(logger, message, ex);
    }

    public static void LogErrorOccurred(this ILogger logger, string message)
    {
        ErrorOccurred(logger, message, null);
    }

    public static void LogWarningDelegate(this ILogger logger, string message)
    {
        Warning(logger, message, null);
    }
}
