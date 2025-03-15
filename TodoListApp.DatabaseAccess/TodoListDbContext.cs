using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Azure.Core.Pipeline;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess;
public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        Assembly contextAssembly = Assembly.GetExecutingAssembly();

        modelBuilder.ApplyConfigurationsFromAssembly(contextAssembly);
    }

    public DbSet<TodoListEntity> TodoLists { get; set; }

    public DbSet<TodoTaskEntity> TodoTasks { get; set; }

    public DbSet<TodoTaskStatusEntity> TodoTasksStatuses { get; set; }
}
