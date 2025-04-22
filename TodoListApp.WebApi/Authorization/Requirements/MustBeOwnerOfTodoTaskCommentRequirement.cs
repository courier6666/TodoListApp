using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements;

/// <summary>
/// Represents a requirement that the current user must be an owner of the specified to-do task comment.
/// </summary>
public class MustBeOwnerOfTodoTaskCommentRequirement : IAuthorizationRequirement
{
}
