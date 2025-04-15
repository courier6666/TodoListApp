using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Models.Constants;

namespace TodoListApp.WebApp.Authorization.Handlers;

public class MustBeAdminHandler : AuthorizationHandler<MustBeAdminRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeAdminRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);

        var user = context.User;

        if (!user.Identity?.IsAuthenticated ?? false)
        {
            context.Fail(new AuthorizationFailureReason(this, "User must be authenticated!"));
        }

        if (user.IsInRole(Roles.Admin))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        context.Fail(new AuthorizationFailureReason(this, "User is not an admin!"));

        return Task.CompletedTask;
    }
}
