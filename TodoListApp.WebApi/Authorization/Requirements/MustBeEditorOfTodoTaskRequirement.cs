using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements;

public class MustBeEditorOfTodoTaskRequirement : IAuthorizationRequirement
{
}
