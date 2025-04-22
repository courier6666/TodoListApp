using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Authorization.Handlers;

/// <summary>
/// Authorization handler that ensures the user has edit permissions on a specific <see cref="TodoTask"/>.
/// </summary>
public class MustBeEditorOfTodoTaskHandler : AuthorizationHandler<MustBeEditorOfTodoTaskRequirement, TodoTask>
{
    private readonly ITodoListWebApiService todoListWebApiService;

    /// <summary>
    /// Initializes a new instance of the <see cref="MustBeEditorOfTodoTaskHandler"/> class.
    /// </summary>
    /// <param name="todoListWebApiService">The service used to verify user permissions for editing TodoLists.</param>
    public MustBeEditorOfTodoTaskHandler(ITodoListWebApiService todoListWebApiService)
    {
        this.todoListWebApiService = todoListWebApiService;
    }

    /// <summary>
    /// Handles the authorization logic to determine whether the current user is permitted to edit the specified <see cref="TodoTask"/>.
    /// </summary>
    /// <param name="context">The authorization context containing the user and claims.</param>
    /// <param name="requirement">The requirement that needs to be fulfilled.</param>
    /// <param name="resource">The <see cref="TodoTask"/> resource being evaluated.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeEditorOfTodoTaskRequirement requirement, TodoTask resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        // If the user is not authenticated, return early
        if (userId == null)
        {
            return;
        }

        // If the TodoTask does not have an associated TodoList, return early
        if (resource.TodoList == null)
        {
            return;
        }

        // Check if the user is allowed to edit the TodoTask
        var result = await this.todoListWebApiService.IsAllowedToEditListByUserAsync(resource.TodoListId, userId.Value);

        // If the user is allowed to edit the TodoTask, succeed the authorization
        if (result.IsSuccess && result.Value)
        {
            context.Succeed(requirement);
        }
        else
        {
            // If the user is not allowed to edit the TodoTask, fail the authorization
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo task by id '{resource.Id}'."));
        }
    }
}
