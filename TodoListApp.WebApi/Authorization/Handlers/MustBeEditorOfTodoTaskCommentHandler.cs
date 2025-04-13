using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers;

public class MustBeEditorOfTodoTaskCommentHandler : AuthorizationHandler<MustBeEditorOfTodoTaskCommentRequirement, TodoTaskComment>
{
    private readonly ITodoListDatabaseService todoListDatabaseService;

    public MustBeEditorOfTodoTaskCommentHandler(ITodoListDatabaseService todoListDatabaseService)
    {
        this.todoListDatabaseService = todoListDatabaseService;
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

        var isEditor = await this.todoListDatabaseService.IsAllowedToEditListByUserAsync(resource.Task.TodoListId, userId.Value);

        if (isEditor)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not an editor of comment by id '{resource.Id}'."));
        }
    }
}
