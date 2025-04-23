using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Interfaces;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Handles authorization to determine whether a user has editor permissions for a specific TodoTaskComment.
    /// </summary>
    public class MustBeEditorOfTodoTaskCommentHandler : AuthorizationHandler<MustBeEditorOfTodoTaskCommentRequirement, TodoTaskComment>
    {
        private readonly ITodoListDatabaseService todoListDatabaseService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MustBeEditorOfTodoTaskCommentHandler"/> class.
        /// </summary>
        /// <param name="todoListDatabaseService">The service used to validate edit permissions for TodoList entities.</param>
        public MustBeEditorOfTodoTaskCommentHandler(ITodoListDatabaseService todoListDatabaseService)
        {
            this.todoListDatabaseService = todoListDatabaseService;
        }

        /// <summary>
        /// Handles the authorization logic to determine whether the current user can edit a specific TodoTaskComment.
        /// </summary>
        /// <param name="context">The authorization context, containing user identity and claims.</param>
        /// <param name="requirement">The requirement to fulfill for authorization success.</param>
        /// <param name="resource">The TodoTaskComment resource being authorized against.</param>
        /// <returns>A task that completes when the requirement check is finished.</returns>
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MustBeEditorOfTodoTaskCommentRequirement requirement,
            TodoTaskComment resource)
        {
            ValidateParameters(context, resource);

            var userId = context.User.GetId();

            // If the user is not authenticated, return early
            if (userId == null)
            {
                return;
            }

            // If the user is not authenticated, return early
            if (resource.Task?.TodoList == null)
            {
                return;
            }

            // Check if the user is allowed to edit the TodoList
            var isEditor = await this.todoListDatabaseService.IsAllowedToEditListByUserAsync(resource.Task.TodoListId, userId.Value);

            // If the user is authorized, succeed the requirement
            if (isEditor)
            {
                context.Succeed(requirement);
            }
            else
            {
                // If the user is not authorized, fail the requirement
                context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not an editor of comment by id '{resource.Id}'."));
            }
        }

        private static void ValidateParameters(AuthorizationHandlerContext context, TodoTaskComment resource)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(resource);
        }
    }
}
