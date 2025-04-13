using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements;

public class MustBeEditorOfTodoTaskCommentRequirement : IAuthorizationRequirement
{
}
