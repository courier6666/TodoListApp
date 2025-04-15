using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Authorization.Handlers;

public class MustBeEditorOfTodoListHandler : AuthorizationHandler<MustBeEditorOfTodoListRequirement, TodoList>
{
    private readonly ITodoListWebApiService todoListWebApiService;

    public MustBeEditorOfTodoListHandler(ITodoListWebApiService todoListWebApiService)
    {
        this.todoListWebApiService = todoListWebApiService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeEditorOfTodoListRequirement requirement, TodoList resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        if (userId == null)
        {
            return;
        }

        var result = await this.todoListWebApiService.IsAllowedToEditListByUserAsync(resource.Id, userId.Value);

        if (result.IsSuccess && result.Value)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo list by id '{resource.Id}'."));
        }
    }
}
