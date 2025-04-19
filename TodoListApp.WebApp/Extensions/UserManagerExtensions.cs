using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Extensions;

public static class UserManagerExtensions
{
    public static async Task<string> GetFullNameOfUserByIdAsync(this UserManager<AppUser> userManager, long userId)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        return (await userManager.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId))?.FullName ?? "[Not found]";
    }

    public static async Task<Dictionary<long, string>> GetFullNamesOfUsersByIds(this UserManager<AppUser> userManager, IEnumerable<long> userIds)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        HashSet<long> uniqueIds = userIds.ToHashSet();

        var fullNamesForUser = await userManager.Users.
            AsNoTracking().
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

    public static async Task<AppUserModel?> GetUserById(this UserManager<AppUser> userManager, long id)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        return await userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).FirstOrDefaultAsync(u => u.Id == id);
    }

    public static async Task<PagingInfo<AppUserModel>> GetUsersByUserNamePagedAsync(this UserManager<AppUser> userManager, int pageLength, int page, string userName)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        var usersQuery = userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).Where(u => u.UserName.Contains(userName ?? string.Empty));

        var usersCount = usersQuery.Count();

        var users = await usersQuery.Skip((page - 1) * pageLength).
            Take(pageLength).
            ToListAsync();

        return new PagingInfo<AppUserModel>(users, usersCount, page, pageLength);
    }

    public static async Task<PagingInfo<AppUserModel>> GetUsersByUserNameAndByUserIdsPagedAsync(this UserManager<AppUser> userManager, int pageLength, int page, string userName, long[] userIds)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        var usersQuery = userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).Where(u => u.UserName.Contains(userName ?? string.Empty) && userIds.Contains(u.Id));

        var usersCount = usersQuery.Count();

        var users = await usersQuery.Skip((page - 1) * pageLength).
            Take(pageLength).
            ToListAsync();

        return new PagingInfo<AppUserModel>(users, usersCount, page, pageLength);
    }

    public static async Task<PagingInfo<AppUserModel>> GetUsersByUserNameAndExcludeUsersByUserIdsPagedAsync(this UserManager<AppUser> userManager, int pageLength, int page, string userName, long[] userIds)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        var usersQuery = userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).Where(u => u.UserName.Contains(userName ?? string.Empty) && !userIds.Contains(u.Id));

        var usersCount = usersQuery.Count();

        var users = await usersQuery.Skip((page - 1) * pageLength).
            Take(pageLength).
            ToListAsync();

        return new PagingInfo<AppUserModel>(users, usersCount, page, pageLength);
    }
}
