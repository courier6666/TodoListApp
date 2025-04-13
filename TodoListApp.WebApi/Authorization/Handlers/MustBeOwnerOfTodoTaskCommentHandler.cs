using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers;

public class MustBeOwnerOfTodoTaskCommentHandler : AuthorizationHandler<MustBeOwnerOfTodoTaskCommentRequirement, TodoTaskComment>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeOwnerOfTodoTaskCommentRequirement requirement, TodoTaskComment resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        if (userId == null)
        {
            return Task.CompletedTask;
        }

        if (resource.Task?.TodoList == null)
        {
            return Task.CompletedTask;
        }

        if (resource.AuthorId == userId || resource.Task.TodoList.AuthorId == userId)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of comment (or is not the owner of the todo list) by id '{resource.Id}'."));
        }

        return Task.CompletedTask;
    }
}
