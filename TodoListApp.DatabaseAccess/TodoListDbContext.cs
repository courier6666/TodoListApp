using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess;
public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoListEntity> TodoLists { get; set; } = default!;

    public DbSet<TodoTaskEntity> TodoTasks { get; set; } = default!;

    public DbSet<TodoTaskStatusEntity> TodoTasksStatuses { get; set; } = default!;

    public DbSet<TodoTaskTagEntity> TodoTaskTags { get; set; } = default!;

    public DbSet<TodoTaskCommentEntity> TodoTaskComments { get; set; } = default!;

    public DbSet<TodoListEditorEntity> TodoListEditors { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ArgumentNullException.ThrowIfNull(modelBuilder);

        Assembly contextAssembly = Assembly.GetExecutingAssembly();

        _ = modelBuilder.ApplyConfigurationsFromAssembly(contextAssembly);
    }
}
