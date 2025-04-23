using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApi.Authorization.Requirements;
using TodoListApp.WebApi.Extensions;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Authorization.Handlers
{
    /// <summary>
    /// Authorization handler that verifies whether the current user is the owner of the specified <see cref="TodoTaskComment"/>
    /// or the owner of the related <see cref="TodoList"/>.
    /// </summary>
    public class MustBeOwnerOfTodoTaskCommentHandler : AuthorizationHandler<MustBeOwnerOfTodoTaskCommentRequirement, TodoTaskComment>
    {
        /// <summary>
        /// Handles the authorization logic for the <see cref="MustBeOwnerOfTodoTaskCommentRequirement"/>.
        /// </summary>
        /// <param name="context">The authorization context containing user claims.</param>
        /// <param name="requirement">The requirement to evaluate.</param>
        /// <param name="resource">The <see cref="TodoTaskComment"/> to evaluate ownership against.</param>
        /// <returns>A completed <see cref="Task"/> representing the asynchronous operation.</returns>
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MustBeOwnerOfTodoTaskCommentRequirement requirement,
            TodoTaskComment resource)
        {
            ValidateParameters(context, resource);

            var userId = context.User.GetId();

            // If the user is not authenticated, fail the requirement
            if (userId == null)
            {
                return Task.CompletedTask;
            }

            // If the resource is not a TodoTaskComment, fail the requirement
            if (resource.Task?.TodoList == null)
            {
                return Task.CompletedTask;
            }

            // Check if the user is the owner of the comment or the owner of the to-do list
            if (resource.AuthorId == userId || resource.Task.TodoList.AuthorId == userId)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(this, $"User by id '{userId}' is not the owner of comment (or is not the owner of the todo list) by id '{resource.Id}'."));
            }

            return Task.CompletedTask;
        }

        private static void ValidateParameters(AuthorizationHandlerContext context, TodoTaskComment resource)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(resource);
        }
    }
}
