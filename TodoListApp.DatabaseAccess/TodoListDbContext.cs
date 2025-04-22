using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess;

/// <summary>
/// Represents the database context for the TodoList application.
/// </summary>
public class TodoListDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to be used by the <see cref="DbContext"/>.</param>
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the DbSet for <see cref="TodoListEntity"/> entities.
    /// </summary>
    public DbSet<TodoListEntity> TodoLists { get; set; } = default!;

    /// <summary>
    /// Gets or sets the DbSet for <see cref="TodoTaskEntity"/> entities.
    /// </summary>
    public DbSet<TodoTaskEntity> TodoTasks { get; set; } = default!;

    /// <summary>
    /// Gets or sets the DbSet for <see cref="TodoTaskStatusEntity"/> entities.
    /// </summary>
    public DbSet<TodoTaskStatusEntity> TodoTasksStatuses { get; set; } = default!;

    /// <summary>
    /// Gets or sets the DbSet for <see cref="TodoTaskTagEntity"/> entities.
    /// </summary>
    public DbSet<TodoTaskTagEntity> TodoTaskTags { get; set; } = default!;

    /// <summary>
    /// Gets or sets the DbSet for <see cref="TodoTaskCommentEntity"/> entities.
    /// </summary>
    public DbSet<TodoTaskCommentEntity> TodoTaskComments { get; set; } = default!;

    /// <summary>
    /// Gets or sets the DbSet for <see cref="TodoListEditorEntity"/> entities.
    /// </summary>
    public DbSet<TodoListEditorEntity> TodoListEditors { get; set; } = default!;

    /// <summary>
    /// Configures the model for the context.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ArgumentNullException.ThrowIfNull(modelBuilder);

        Assembly contextAssembly = Assembly.GetExecutingAssembly();

        _ = modelBuilder.ApplyConfigurationsFromAssembly(contextAssembly);
    }
}
