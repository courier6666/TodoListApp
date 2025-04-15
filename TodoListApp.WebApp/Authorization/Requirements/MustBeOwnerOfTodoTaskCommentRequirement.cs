using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApp.Authorization.Requirements;

public class MustBeOwnerOfTodoTaskCommentRequirement : IAuthorizationRequirement
{
}
