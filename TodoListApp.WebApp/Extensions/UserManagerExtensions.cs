using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Identity;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Extensions;

/// <summary>
/// Provides extension methods for <see cref="UserManager{AppUser}"/> to simplify user management operations.
/// </summary>
public static class UserManagerExtensions
{
    /// <summary>
    /// Retrieves the full name of a user based on the user ID.
    /// </summary>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to manage users.</param>
    /// <param name="userId">The ID of the user whose full name is to be retrieved.</param>
    /// <returns>The full name of the user, or "[Not found]" if the user is not found.</returns>
    public static async Task<string> GetFullNameOfUserByIdAsync(this UserManager<AppUser> userManager, long userId)
    {
        ValidateUserManager(userManager);

        return (await userManager.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId))?.FullName ?? "[Not found]";
    }

    /// <summary>
    /// Retrieves a dictionary of user IDs and their corresponding full names for a given set of user IDs.
    /// </summary>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to manage users.</param>
    /// <param name="userIds">A collection of user IDs whose full names are to be retrieved.</param>
    /// <returns>A dictionary mapping user IDs to their full names, with "[Not found]" for any user ID that does not exist.</returns>
    public static async Task<Dictionary<long, string>> GetFullNamesOfUsersByIds(this UserManager<AppUser> userManager, IEnumerable<long> userIds)
    {
        ValidateUserManager(userManager);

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

    /// <summary>
    /// Retrieves the user details (username, first name, last name) for a user by their ID.
    /// </summary>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to manage users.</param>
    /// <param name="id">The ID of the user whose details are to be retrieved.</param>
    /// <returns>An <see cref="AppUserModel"/> representing the user details, or <c>null</c> if no user is found.</returns>
    public static async Task<AppUserModel?> GetUserById(this UserManager<AppUser> userManager, long id)
    {
        ValidateUserManager(userManager);

        return await userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).FirstOrDefaultAsync(u => u.Id == id);
    }

    /// <summary>
    /// Retrieves a paged list of users filtered by username.
    /// </summary>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to manage users.</param>
    /// <param name="pageLength">The number of users to return per page.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="userName">The username filter to apply when searching for users.</param>
    /// <returns>A <see cref="PagingInfo{AppUserModel}"/> containing the paged list of users.</returns>
    public static async Task<PagingInfo<AppUserModel>> GetUsersByUserNamePagedAsync(this UserManager<AppUser> userManager, int pageLength, int page, string userName)
    {
        ValidateUserManager(userManager);

        var usersQuery = userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).Where(u => u.UserName.Contains(userName ?? string.Empty));

        var usersCount = await usersQuery.CountAsync();

        var users = await usersQuery.Skip((page - 1) * pageLength).
            Take(pageLength).
            ToListAsync();

        return new PagingInfo<AppUserModel>(users, usersCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves a paged list of users filtered by username and a set of user IDs.
    /// </summary>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to manage users.</param>
    /// <param name="pageLength">The number of users to return per page.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="userName">The username filter to apply when searching for users.</param>
    /// <param name="userIds">The user IDs to filter the search results.</param>
    /// <returns>A <see cref="PagingInfo{AppUserModel}"/> containing the paged list of users.</returns>
    public static async Task<PagingInfo<AppUserModel>> GetUsersByUserNameAndByUserIdsPagedAsync(this UserManager<AppUser> userManager, int pageLength, int page, string userName, long[] userIds)
    {
        ValidateUserManager(userManager);

        var usersQuery = userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).Where(u => u.UserName.Contains(userName ?? string.Empty) && userIds.Contains(u.Id));

        var usersCount = await usersQuery.CountAsync();

        var users = await usersQuery.Skip((page - 1) * pageLength).
            Take(pageLength).
            ToListAsync();

        return new PagingInfo<AppUserModel>(users, usersCount, page, pageLength);
    }

    /// <summary>
    /// Retrieves a paged list of users filtered by username and excluding a set of user IDs.
    /// </summary>
    /// <param name="userManager">The <see cref="UserManager{AppUser}"/> instance used to manage users.</param>
    /// <param name="pageLength">The number of users to return per page.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="userName">The username filter to apply when searching for users.</param>
    /// <param name="userIds">The user IDs to exclude from the search results.</param>
    /// <returns>A <see cref="PagingInfo{AppUserModel}"/> containing the paged list of users.</returns>
    public static async Task<PagingInfo<AppUserModel>> GetUsersByUserNameAndExcludeUsersByUserIdsPagedAsync(this UserManager<AppUser> userManager, int pageLength, int page, string userName, long[] userIds)
    {
        ValidateUserManager(userManager);

        var usersQuery = userManager.Users.AsNoTracking().Select(u => new AppUserModel()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            LastName = u.LastName,
            FirstName = u.FirstName,
        }).Where(u => u.UserName.Contains(userName ?? string.Empty) && !userIds.Contains(u.Id));

        var usersCount = await usersQuery.CountAsync();

        var users = await usersQuery.Skip((page - 1) * pageLength).
            Take(pageLength).
            ToListAsync();

        return new PagingInfo<AppUserModel>(users, usersCount, page, pageLength);
    }

    private static void ValidateUserManager(UserManager<AppUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(userManager);
    }
}
