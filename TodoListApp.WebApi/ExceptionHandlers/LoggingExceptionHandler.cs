using Microsoft.AspNetCore.Diagnostics;

namespace TodoListApp.WebApi.ExceptionHandlers;

public class LoggingExceptionHandler : IExceptionHandler
{
    private readonly ILogger<LoggingExceptionHandler> logger;

    public LoggingExceptionHandler(ILogger<LoggingExceptionHandler> logger)
    {
        this.logger = logger;
    }

    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var exceptionMessage = exception.Message;
        logger.LogError(
            "Error Message: {exceptionMessage}, Time of occurrence {time}",
            exceptionMessage, DateTime.UtcNow);

        return ValueTask.FromResult(false);
    }
}
