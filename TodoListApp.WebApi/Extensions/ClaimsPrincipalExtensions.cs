using System.Security.Claims;

namespace TodoListApp.WebApi.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="ClaimsPrincipal"/> to extract custom claim values.
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>
        /// Retrieves the user ID from the claims of the <see cref="ClaimsPrincipal"/>.
        /// If the user ID is found in the claims and can be successfully parsed as a long, it returns the ID.
        /// Otherwise, it returns null.
        /// </summary>
        /// <param name="claimsPrincipal">The <see cref="ClaimsPrincipal"/> object representing the current user.</param>
        /// <returns>The user ID as a <see cref="long"/> if found and parsable, otherwise null.</returns>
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
}
