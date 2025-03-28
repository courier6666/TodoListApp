using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoTaskEntityConfiguration : IEntityTypeConfiguration<TodoTaskEntity>
{
    public void Configure(EntityTypeBuilder<TodoTaskEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(t => t.Id);

        _ = builder.Property(e => e.Title).
                HasMaxLength(200).
                IsRequired();

        _ = builder.Property(e => e.Description).
                HasMaxLength(2048).
                IsRequired();

        _ = builder.Property(e => e.AssigneeId).
                IsRequired(false);

        _ = builder.HasOne(t => t.Status).
                WithMany().
                HasForeignKey(t => t.StatusId);

        _ = builder.Property(t => t.StatusId).
                IsRequired();

        _ = builder.Property(t => t.StatusId).
                HasDefaultValue(1);

        _ = builder.ToTable(t => t.HasCheckConstraint("CK_TaskDueDateLargerThanCreateDate", "[TaskDueDate] >= [CreatedDate]"));

        _ = builder.HasOne(t => t.TodoList).
                WithMany(t => t.Tasks).
                HasForeignKey(t => t.TodoListId);

        _ = builder.HasMany(t => t.Tags).
                WithMany(t => t.Tasks);

        _ = builder.HasMany(t => t.Comments).
                WithOne(c => c.Task).
                HasForeignKey(c => c.TaskId).
                OnDelete(DeleteBehavior.Cascade);
    }
}
