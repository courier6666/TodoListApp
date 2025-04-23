using Microsoft.AspNetCore.Authorization;

namespace TodoListApp.WebApi.Authorization.Handlers;

public static class ParamValidation
{
    public static void ValidateParameters(AuthorizationHandlerContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
    }

    public static void ValidateParameters<TResource>(AuthorizationHandlerContext context, TResource resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resource);
    }
}
