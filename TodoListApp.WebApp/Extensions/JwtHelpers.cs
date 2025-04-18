using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TodoListApp.WebApp.Identity;

namespace TodoListApp.WebApp.Extensions;

public static class JwtHelpers
{
    public static List<Claim> GetClaims(this AppUser user, UserManager<AppUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(userManager);

        List<Claim> claims = new List<Claim>()
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
        };

        foreach (var claim in userManager.GetRolesAsync(user).Result.Select(r => new Claim(ClaimTypes.Role, r)))
        {
            claims.Add(claim);
        }

        return claims;
    }
}
