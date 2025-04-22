using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Authorization.Requirements;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Authorization.Handlers;

/// <summary>
/// Handles the authorization logic to ensure the user is allowed to edit a specific TodoList.
/// </summary>
public class MustBeEditorOfTodoListHandler : AuthorizationHandler<MustBeEditorOfTodoListRequirement, TodoList>
{
    private readonly ITodoListWebApiService todoListWebApiService;

    /// <summary>
    /// Initializes a new instance of the <see cref="MustBeEditorOfTodoListHandler"/> class.
    /// </summary>
    /// <param name="todoListWebApiService">The service that provides access to TodoList data.</param>
    public MustBeEditorOfTodoListHandler(ITodoListWebApiService todoListWebApiService)
    {
        this.todoListWebApiService = todoListWebApiService;
    }

    /// <summary>
    /// Handles the requirement to check if the user is authorized to edit a specific TodoList.
    /// </summary>
    /// <param name="context">The <see cref="AuthorizationHandlerContext"/> containing the user's authorization information.</param>
    /// <param name="requirement">The requirement to check if the user is authorized to edit the TodoList.</param>
    /// <param name="resource">The <see cref="TodoList"/> resource that the user wants to edit.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustBeEditorOfTodoListRequirement requirement, TodoList resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);

        var userId = context.User.GetId();

        // If the user is not authenticated, return early
        if (userId == null)
        {
            return;
        }

        // Check if the user is allowed to edit the TodoList
        var result = await this.todoListWebApiService.IsAllowedToEditListByUserAsync(resource.Id, userId.Value);

        // If the user is authorized, succeed the requirement
        if (result.IsSuccess && result.Value)
        {
            context.Succeed(requirement);
        }
        else
        {
            // If the user is not authorized, fail the requirement
            context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo list by id '{resource.Id}'."));
        }
    }
}
