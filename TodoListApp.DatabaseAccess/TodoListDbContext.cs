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

    public DbSet<TodoListEntity> TodoLists { get; set; }

    public DbSet<TodoTaskEntity> TodoTasks { get; set; }

    public DbSet<TodoTaskStatusEntity> TodoTasksStatuses { get; set; }

    public DbSet<TodoTaskTagEntity> TodoTaskTags { get; set; }

    public DbSet<TodoTaskCommentEntity> TodoTaskComments { get; set; }

    public DbSet<TodoListEditorEntity> TodoListEditors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ArgumentNullException.ThrowIfNull(modelBuilder);

        Assembly contextAssembly = Assembly.GetExecutingAssembly();

        _ = modelBuilder.ApplyConfigurationsFromAssembly(contextAssembly);
    }
}
