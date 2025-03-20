using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoTaskStatusEntityConfiguration : IEntityTypeConfiguration<TodoTaskStatusEntity>
{
    public void Configure(EntityTypeBuilder<TodoTaskStatusEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(t => t.Id);

        _ = builder.Property(t => t.StatusName).
                IsRequired();

        _ = builder.HasIndex(t => t.StatusName).
                IsUnique();

        _ = builder.Property(t => t.StatusName).
                HasMaxLength(64);
    }
}
