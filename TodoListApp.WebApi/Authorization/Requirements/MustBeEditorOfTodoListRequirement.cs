using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements
{
    /// <summary>
    /// Represents a requirement that the current user must be an editor of the specified to-do list.
    /// </summary>
    public class MustBeEditorOfTodoListRequirement : IAuthorizationRequirement
    {
    }
}
