using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Authorization.Handlers;

public class MustBeEditorOfTodoTaskCommentHandler : AuthorizationHandler<MustBeEditorOfTodoTaskCommentRequirement, TodoTaskComment>
{
    private readonly ITodoListWebApiService todoListWebApiService;

    public MustBeEditorOfTodoTaskCommentHandler(ITodoListWebApiService todoListWebApiService)
    {
        this.todoListWebApiService = todoListWebApiService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeEditorOfTodoTaskCommentRequirement requirement, TodoTaskComment resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        if (userId == null)
        {
            return;
        }

        if (resource.Task?.TodoList == null)
        {
            return;
        }

        var result = await this.todoListWebApiService.IsAllowedToEditListByUserAsync(resource.Task.TodoListId, userId.Value);

        if (result.IsSuccess && result.Value)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not an editor of comment by id '{resource.Id}'."));
        }
    }
}
