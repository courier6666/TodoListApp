using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Requirements
{
    public class MustBeAdminRequierement : IAuthorizationRequirement
    {
    }
}
