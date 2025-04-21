using System.Net.Http.Headers;

namespace TodoListApp.WebApp.Middleware;

public class JwtTokenCookieRetrievalMiddleware
{
    private readonly RequestDelegate next;

    public JwtTokenCookieRetrievalMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var accessToken = context.Request.Cookies["jwt"];

        if (!string.IsNullOrEmpty(accessToken))
        {
            context.Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken).ToString();
        }

        await this.next(context);
    }
}

public static class JwtTokenCookieRetrievalMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtTokenRetrievalMiddleware(this IApplicationBuilder applicationBuilder)
    {
        _ = applicationBuilder.UseMiddleware<JwtTokenCookieRetrievalMiddleware>();
        return applicationBuilder;
    }
}
