using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Authorization.Handlers;

public class MustBeEditorOfTodoTaskHandler : AuthorizationHandler<MustBeEditorOfTodoTaskRequirement, TodoTask>
{
    private readonly ITodoListWebApiService todoListWebApiService;

    public MustBeEditorOfTodoTaskHandler(ITodoListWebApiService todoListWebApiService)
    {
        this.todoListWebApiService = todoListWebApiService;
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

        var result = await this.todoListWebApiService.IsAllowedToEditListByUserAsync(resource.TodoListId, userId.Value);

        if (result.IsSuccess && result.Value)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo task by id '{resource.Id}'."));
        }
    }
}
