using System.Security.Claims;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Helpers
{
    /// <summary>
    /// Helper class for retrieving user-related information from the HTTP context.
    /// Implements <see cref="IUserContextRetrievalHelper"/>.
    /// </summary>
    public class UserHttpContextRetriveval : IUserContextRetrievalHelper
    {
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserHttpContextRetriveval"/> class.
        /// </summary>
        /// <param name="httpContextAccessor">The HTTP context accessor to retrieve the current HTTP context.</param>
        public UserHttpContextRetriveval(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets the user ID from the HTTP context, or 0 if it cannot be parsed.
        /// </summary>
        public long Id
        {
            get
            {
                string? id = this.httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
                bool result = long.TryParse(id, out long resultId);

                // Return 0 if the ID cannot be parsed.
                if (!result)
                {
                    return 0;
                }

                return resultId;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the current user is authenticated.
        /// </summary>
        public bool IsAuthenticated => this.httpContextAccessor?.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        /// <summary>
        /// Gets a value indicating whether the current user is an admin.
        /// </summary>
        public bool IsAdmin => this.httpContextAccessor?.HttpContext?.User.IsInRole(Roles.Admin) ?? false;
    }
}
