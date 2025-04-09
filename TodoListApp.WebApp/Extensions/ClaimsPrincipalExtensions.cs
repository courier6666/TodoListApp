using System.Security.Claims;

namespace TodoListApp.WebApp.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static long? GetUserId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return null;
        }

        _ = long.TryParse(userId, out var userIdClaim);

        return userIdClaim;
    }

    public static bool IsUserAuthenticated(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        return principal.Identity!.IsAuthenticated;
    }
}
