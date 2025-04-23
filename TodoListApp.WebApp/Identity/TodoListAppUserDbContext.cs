using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApp.Identity
{
    /// <summary>
    /// Represents the database context for the application, handling user-related data
    /// and extending the IdentityDbContext for user authentication and management.
    /// </summary>
    public class TodoListAppUserDbContext : IdentityDbContext<AppUser, IdentityRole<long>, long>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListAppUserDbContext"/> class.
        /// </summary>
        /// <param name="dbContextOptions">The options to configure the context with.</param>
        public TodoListAppUserDbContext(DbContextOptions<TodoListAppUserDbContext> dbContextOptions)
            : base(dbContextOptions)
        {
        }

        /// <summary>
        /// Configures the model by applying configurations from the assembly
        /// and setting up the Identity-related models.
        /// </summary>
        /// <param name="builder">The <see cref="ModelBuilder"/> to configure the models.</param>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Ensure the builder is not null
            ArgumentNullException.ThrowIfNull(builder);

            Assembly? assembly = Assembly.GetAssembly(typeof(TodoListAppUserDbContext));

            // Apply configurations from the assembly containing this DbContext class
            _ = builder.ApplyConfigurationsFromAssembly(assembly!);
        }
    }
}
