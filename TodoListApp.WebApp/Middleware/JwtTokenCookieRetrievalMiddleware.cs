using System.Net.Http.Headers;

namespace TodoListApp.WebApp.Middleware
{
    /// <summary>
    /// Middleware that retrieves a JWT token from the cookies and adds it to the Authorization header.
    /// </summary>
    public class JwtTokenCookieRetrievalMiddleware
    {
        private readonly RequestDelegate next;

        /// <summary>
        /// Initializes a new instance of the <see cref="JwtTokenCookieRetrievalMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        public JwtTokenCookieRetrievalMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        /// <summary>
        /// Retrieves the JWT token from the cookies and sets it in the Authorization header.
        /// </summary>
        /// <param name="context">The <see cref="HttpContext"/> for the current request.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            // Get the JWT token from the cookies
            var accessToken = context.Request.Cookies["jwt"];

            // If the token exists, add it to the Authorization header
            if (!string.IsNullOrEmpty(accessToken))
            {
                context.Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken).ToString();
            }

            // Call the next middleware in the pipeline
            await this.next(context);
        }
    }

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
}
