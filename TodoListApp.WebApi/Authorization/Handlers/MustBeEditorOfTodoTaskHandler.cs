using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers;

public class MustBeEditorOfTodoTaskHandler : AuthorizationHandler<MustBeEditorOfTodoTaskRequirement, TodoTask>
{
    private readonly ITodoListDatabaseService todoListDatabaseService;

    public MustBeEditorOfTodoTaskHandler(ITodoListDatabaseService todoListDatabaseService)
    {
        this.todoListDatabaseService = todoListDatabaseService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeEditorOfTodoTaskRequirement requirement, TodoTask resource)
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

        var isEditor = await this.todoListDatabaseService.IsAllowedToEditListByUserAsync(resource.TodoListId, userId.Value);

        if (isEditor)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo list by id '{resource.Id}'."));
        }
    }
}
