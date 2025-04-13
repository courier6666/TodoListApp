using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Constants;
using TodoListApp.WebApi.Authorization.Requirements;

namespace TodoListApp.WebApi.Authorization.Handlers;

public class MustBeAdminHandler : AuthorizationHandler<MustBeAdminRequierement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeAdminRequierement requirement)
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
