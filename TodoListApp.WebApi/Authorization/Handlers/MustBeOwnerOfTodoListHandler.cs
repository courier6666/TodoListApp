using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Authorization handler that checks if the current user is the owner of the specified <see cref="TodoList"/>.
    /// </summary>
    public class MustBeOwnerOfTodoListHandler : AuthorizationHandler<MustBeOwnerOfTodoListRequirement, TodoList>
    {
        /// <summary>
        /// Handles the authorization logic to determine whether the current user is the owner of the given <see cref="TodoList"/>.
        /// </summary>
        /// <param name="context">The authorization context containing user claims.</param>
        /// <param name="requirement">The requirement being checked.</param>
        /// <param name="resource">The <see cref="TodoList"/> resource to evaluate ownership against.</param>
        /// <returns>A completed <see cref="Task"/>.</returns>
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MustBeOwnerOfTodoListRequirement requirement,
            TodoList resource)
        {
            ValidateParameters(context, resource);

            var user = context.User;

            // If the user is not authenticated, return early
            if (!user.Identity?.IsAuthenticated ?? false)
            {
                context.Fail(new AuthorizationFailureReason(this, "User must be authenticated!"));
            }

            var userId = user.GetId() ?? 0;

            // Check if the user is the owner of the TodoList
            if (resource.AuthorId == userId)
            {
                context.Succeed(requirement);
            }
            else
            {
                // If the user is not the owner, check if they are an editor
                context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of todo list by id '{resource.Id}'."));
            }

            return Task.CompletedTask;
        }

        private static void ValidateParameters(AuthorizationHandlerContext context, TodoList resource)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(resource);
        }
    }
}
