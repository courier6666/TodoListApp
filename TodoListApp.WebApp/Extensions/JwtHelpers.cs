using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TodoListApp.WebApp.Identity;

namespace TodoListApp.WebApp.Extensions;

/// <summary>
/// Provides helper methods for working with JWT claims in the TodoList application.
/// </summary>
public static class JwtHelpers
{
    /// <summary>
    /// Generates a collection of claims for the specified <see cref="AppUser"/> using the provided <see cref="UserManager{AppUser}"/>.
    /// </summary>
    /// <param name="user">The <see cref="AppUser"/> object for which claims are to be generated.</param>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to retrieve the user's roles.</param>
    /// <returns>A collection of <see cref="Claim"/> objects representing the user's claims.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="user"/> or <paramref name="userManager"/> is <c>null</c>.</exception>
    public static ICollection<Claim> GetClaims(this AppUser user, UserManager<AppUser> userManager)
    {
        ValidateUserAndUserManager(user, userManager);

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

    private static void ValidateUserAndUserManager(AppUser user, UserManager<AppUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(userManager);
    }
}
