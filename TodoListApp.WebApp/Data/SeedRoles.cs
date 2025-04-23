using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Data;

/// <summary>
/// Provides functionality to seed predefined roles into the system during application startup.
/// </summary>
public static class SeedRoles
{
    /// <summary>
    /// Seeds the default roles ("User" and "Admin") into the Identity system if they do not already exist.
    /// </summary>
    /// <param name="app">The <see cref="IApplicationBuilder"/> instance used to access application services.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="app"/> is null.</exception>
    public static async Task SeedRolesAsync(IApplicationBuilder app)
    {
        ValidateApp(app);

        using var scope = app.ApplicationServices.CreateScope();
        using var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<long>>>();

        string[] roles = new string[] { "User", "Admin" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                _ = await roleManager.CreateAsync(new IdentityRole<long>(role));
            }
        }
    }

    private static void ValidateApp(IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
    }
}
