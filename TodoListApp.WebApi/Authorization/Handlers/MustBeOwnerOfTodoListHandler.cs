using Microsoft.AspNetCore.Authorization;
using TodoListApp.DatabaseAccess;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers;

public class MustBeOwnerOfTodoListHandler : AuthorizationHandler<MustBeOwnerOfTodoListRequirement, TodoList>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeOwnerOfTodoListRequirement requirement, TodoList resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var user = context.User;

        if (!user.Identity?.IsAuthenticated ?? false)
        {
            context.Fail(new AuthorizationFailureReason(this, "User must be authenticated!"));
        }

        var userId = user.GetId() ?? 0;

        if (resource.AuthorId == userId)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of todo list by id '{resource.Id}'."));
        }

        return Task.CompletedTask;
    }
}
