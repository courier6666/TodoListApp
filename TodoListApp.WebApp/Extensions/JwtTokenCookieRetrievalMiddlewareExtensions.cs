using TodoListApp.WebApp.Middleware;

namespace TodoListApp.WebApp.Extensions;

/// <summary>
/// Extension methods for <see cref="IApplicationBuilder"/> to use the <see cref="JwtTokenCookieRetrievalMiddleware"/>.
/// </summary>
public static class JwtTokenCookieRetrievalMiddlewareExtensions
{
    /// <summary>
    /// Adds the <see cref="JwtTokenCookieRetrievalMiddleware"/> to the application's request pipeline.
    /// </summary>
    /// <param name="applicationBuilder">The application builder to configure the middleware.</param>
    /// <returns>The updated <see cref="IApplicationBuilder"/> instance.</returns>
    public static IApplicationBuilder UseJwtTokenRetrievalMiddleware(this IApplicationBuilder applicationBuilder)
    {
        _ = applicationBuilder.UseMiddleware<JwtTokenCookieRetrievalMiddleware>();
        return applicationBuilder;
    }
}
