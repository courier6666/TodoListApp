using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApp.Identity;

public class TodoListAppUserDbContext : IdentityDbContext<AppUser, IdentityRole<long>, long>
{
    public TodoListAppUserDbContext(DbContextOptions<TodoListAppUserDbContext> dbContextOptions)
        : base(dbContextOptions)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ApplyConfigurationsFromAssembly(Assembly.GetAssembly(typeof(TodoListAppUserDbContext))
            !);
    }
}
