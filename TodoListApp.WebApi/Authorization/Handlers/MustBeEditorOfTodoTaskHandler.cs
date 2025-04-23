using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Authorization handler that ensures the user has edit permissions on a specific <see cref="TodoTask"/>.
    /// </summary>
    public class MustBeEditorOfTodoTaskHandler : AuthorizationHandler<MustBeEditorOfTodoTaskRequirement, TodoTask>
    {
        private readonly ITodoListDatabaseService todoListDatabaseService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MustBeEditorOfTodoTaskHandler"/> class.
        /// </summary>
        /// <param name="todoListDatabaseService">The service used to verify user permissions for editing TodoLists.</param>
        public MustBeEditorOfTodoTaskHandler(ITodoListDatabaseService todoListDatabaseService)
        {
            this.todoListDatabaseService = todoListDatabaseService;
        }

        /// <summary>
        /// Handles the authorization logic to determine whether the current user is permitted to edit the specified <see cref="TodoTask"/>.
        /// </summary>
        /// <param name="context">The authorization context containing the user and claims.</param>
        /// <param name="requirement">The requirement that needs to be fulfilled.</param>
        /// <param name="resource">The <see cref="TodoTask"/> resource being evaluated.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MustBeEditorOfTodoTaskRequirement requirement,
            TodoTask resource)
        {
            ValidateParameters(context, resource);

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
            var isEditor = await this.todoListDatabaseService.IsAllowedToEditListByUserAsync(resource.TodoListId, userId.Value);

            // If the user is allowed to edit the TodoTask, succeed the authorization
            if (isEditor)
            {
                context.Succeed(requirement);
            }
            else
            {
                // If the user is not allowed to edit the TodoTask, fail the authorization
                context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo task by id '{resource.Id}'."));
            }
        }

        private static void ValidateParameters(AuthorizationHandlerContext context, TodoTask resource)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(resource);
        }
    }
}
