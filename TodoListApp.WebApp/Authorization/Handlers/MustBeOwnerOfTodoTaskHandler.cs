using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Authorization.Handlers;

public class MustBeOwnerOfTodoTaskHandler : AuthorizationHandler<MustBeOwnerOfTodoTaskRequirement, TodoTask>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeOwnerOfTodoTaskRequirement requirement, TodoTask resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        if (userId == null)
        {
            return;
        }

        if (resource.TodoList == null)
        {
            return;
        }

        if (resource.TodoList.AuthorId == userId)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of todo task by id '{resource.Id}'."));
        }
    }
}
