using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements
{
    /// <summary>
    /// Represents a requirement that the current user must be an administrator.
    /// </summary>
    public class MustBeAdminRequierement : IAuthorizationRequirement
    {
    }
}
