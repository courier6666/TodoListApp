using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Data;

public class SeedRoles
{
    public static async Task SeedRolesAsync(IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        using var scope = app.ApplicationServices.CreateScope();
        using var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<long>>>();

        string[] roles = ["User", "Admin"];

        var r = await roleManager.RoleExistsAsync("User");

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<long>(role));
            }
        }
    }
}
