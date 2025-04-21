using TodoListApp.SharedFeatures.Extensions;

namespace TodoListApp.WebApp.Middleware;

public class GlobalExceptionLoggingMiddleware
{
    private readonly RequestDelegate next;

    private readonly ILogger<GlobalExceptionLoggingMiddleware> logger;

    public GlobalExceptionLoggingMiddleware(RequestDelegate next, ILogger<GlobalExceptionLoggingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await this.next(context);
        }
        catch (Exception ex)
        {
            this.logger.LogErrorOccurred($"An error has occured during application execution!", ex);
            throw;
        }
    }
}
