using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers;

public class MustBeOwnerOfTodoTaskHandler : AuthorizationHandler<MustBeOwnerOfTodoTaskRequirement, TodoTask>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeOwnerOfTodoTaskRequirement requirement, TodoTask resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        if (userId == null)
        {
            return Task.CompletedTask;
        }

        if (resource.TodoList == null)
        {
            return Task.CompletedTask;
        }

        if (resource.TodoList.AuthorId == userId)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of todo task by id '{resource.Id}'."));
        }

        return Task.CompletedTask;
    }
}
