using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Data;

public static class SeedRoles
{
    public static async Task SeedRolesAsync(IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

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
}
