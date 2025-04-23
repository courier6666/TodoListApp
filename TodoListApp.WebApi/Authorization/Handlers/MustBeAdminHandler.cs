using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Authorization.Requirements;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Handles the authorization logic to ensure the user has the "Admin" role.
    /// </summary>
    public class MustBeAdminHandler : AuthorizationHandler<MustBeAdminRequirement>
    {
        /// <summary>
        /// Handles the requirement to check if the user is an admin.
        /// </summary>
        /// <param name="context">The <see cref="AuthorizationHandlerContext"/> containing the user's authorization information.</param>
        /// <param name="requirement">The requirement that the user must fulfill, in this case, being an admin.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeAdminRequirement requirement)
        {
            ValidateParameters(context);

            var user = context.User;

            // Ensure the user is authenticated
            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Fail(new AuthorizationFailureReason(this, "User must be authenticated!"));
                return Task.CompletedTask;
            }

            // If the user is an admin, succeed
            if (user.IsInRole(Roles.Admin))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // If the user is not an admin, fail
            context.Fail(new AuthorizationFailureReason(this, "User is not an admin!"));

            return Task.CompletedTask;
        }

        private void ValidateParameters(AuthorizationHandlerContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
        }
    }
}
