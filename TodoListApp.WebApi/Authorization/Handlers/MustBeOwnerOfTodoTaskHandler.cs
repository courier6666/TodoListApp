using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Authorization handler that checks if the current user is the owner of the <see cref="TodoTask"/>.
    /// </summary>
    public class MustBeOwnerOfTodoTaskHandler : AuthorizationHandler<MustBeOwnerOfTodoTaskRequirement, TodoTask>
    {
        /// <summary>
        /// Handles the authorization logic for <see cref="MustBeOwnerOfTodoTaskRequirement"/>.
        /// </summary>
        /// <param name="context">The authorization context containing user claims.</param>
        /// <param name="requirement">The requirement being evaluated.</param>
        /// <param name="resource">The <see cref="TodoTask"/> resource being accessed.</param>
        /// <returns>A completed <see cref="Task"/> representing the authorization operation.</returns>
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MustBeOwnerOfTodoTaskRequirement requirement,
            TodoTask resource)
        {
            ValidateParameters(context, resource);

            var userId = context.User.GetId();

            // If the user is not authenticated, return early
            if (userId == null)
            {
                return Task.CompletedTask;
            }

            // If the resource is null, return early
            if (resource.TodoList == null)
            {
                return Task.CompletedTask;
            }

            // Check if the user is the owner of the TodoTask
            if (resource.TodoList.AuthorId == userId)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of todo task by id '{resource.Id}'."));
            }

            return Task.CompletedTask;
        }

        private static void ValidateParameters(AuthorizationHandlerContext context, TodoTask resource)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(resource);
        }
    }
}
