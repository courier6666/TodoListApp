using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements
{
    /// <summary>
    /// Represents a requirement that the current user must be the owner of the specified to-do list.
    /// </summary>
    public class MustBeOwnerOfTodoListRequirement : IAuthorizationRequirement
    {
    }
}
