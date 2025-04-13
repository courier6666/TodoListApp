using System.Security.Claims;

namespace TodoListApp.WebApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static long? GetId(this ClaimsPrincipal claimsPrincipal)
    {
        var foundUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (foundUserId == null)
        {
            return null;
        }

        bool canBeParsed = long.TryParse(foundUserId, out var id);

        return canBeParsed ? id : null;
    }
}
