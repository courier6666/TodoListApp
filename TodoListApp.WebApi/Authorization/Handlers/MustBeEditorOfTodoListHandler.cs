using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Handles the authorization logic to ensure the user is allowed to edit a specific TodoList.
    /// </summary>
    public class MustBeEditorOfTodoListHandler : AuthorizationHandler<MustBeEditorOfTodoListRequirement, TodoList>
    {
        private readonly ITodoListDatabaseService todoListDatabaseService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MustBeEditorOfTodoListHandler"/> class.
        /// </summary>
        /// <param name="todoListDatabaseService">The service that provides access to TodoList data.</param>
        public MustBeEditorOfTodoListHandler(ITodoListDatabaseService todoListDatabaseService)
        {
            this.todoListDatabaseService = todoListDatabaseService;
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
            ValidateParameters(context, resource);

            var userId = context.User.GetId();

            // If the user is not authenticated, return early
            if (userId == null)
            {
                return;
            }

            // Check if the user is allowed to edit the TodoList
            var isEditor = await this.todoListDatabaseService.IsAllowedToEditListByUserAsync(resource.Id, userId.Value);

            // If the user is authorized, succeed the requirement
            if (isEditor)
            {
                context.Succeed(requirement);
            }
            else
            {
                // If the user is not authorized, fail the requirement
                context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not authorized to edit todo list by id '{resource.Id}'."));
            }
        }

        private static void ValidateParameters(AuthorizationHandlerContext context, TodoList resource)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(resource);
        }
    }
}
