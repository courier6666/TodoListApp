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
            ValidateHttpContext(context);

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

        private static void ValidateHttpContext(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
        }
    }
}
