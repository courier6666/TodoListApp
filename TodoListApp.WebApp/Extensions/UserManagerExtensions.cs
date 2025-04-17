using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Identity;

namespace TodoListApp.WebApp.Extensions;

public static class UserManagerExtensions
{
    public static async Task<string> GetFullNameOfUserByIdAsync(this UserManager<AppUser> userManager, long userId)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        return (await userManager.Users.FirstOrDefaultAsync(u => u.Id == userId))?.FullName ?? "[Not found]";
    }

    public static async Task<Dictionary<long, string>> GetFullNamesOfUsersByIds(this UserManager<AppUser> userManager, IEnumerable<long> userIds)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        HashSet<long> uniqueIds = userIds.ToHashSet();

        var fullNamesForUser = await userManager.Users.
            Where(u => uniqueIds.Contains(u.Id)).
            Select(u => new { u.FullName, UserId = u.Id }).
            ToListAsync();

        Dictionary<long, string> userIdsToFullNames = new Dictionary<long, string>();

        foreach (var userIdWithFullName in fullNamesForUser)
        {
            userIdsToFullNames[userIdWithFullName.UserId] = userIdWithFullName.FullName;
        }

        foreach (var userId in uniqueIds)
        {
            _ = userIdsToFullNames.TryAdd(userId, "[Not found]");
        }

        return userIdsToFullNames;
    }
}
