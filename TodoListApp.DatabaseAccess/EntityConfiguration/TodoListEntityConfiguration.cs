using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoListEntityConfiguration : IEntityTypeConfiguration<TodoListEntity>
{
    public void Configure(EntityTypeBuilder<TodoListEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(e => e.Id);

        _ = builder.Property(e => e.Title).
                HasMaxLength(200).
                IsRequired();

        _ = builder.Property(e => e.Description).
                HasMaxLength(2048).
                IsRequired();

        _ = builder.HasMany(e => e.Tasks).
                WithOne(t => t.TodoList).
                HasForeignKey(t => t.TodoListId).
                OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasMany(e => e.Editors).
            WithOne(e => e.TodoList).
            HasForeignKey(e => e.TodoListId).
            OnDelete(DeleteBehavior.Cascade);
    }
}
