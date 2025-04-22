using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;

/// <summary>
/// Configures the entity settings for <see cref="TodoTaskStatusEntity"/>.
/// </summary>
public class TodoTaskStatusEntityConfiguration : IEntityTypeConfiguration<TodoTaskStatusEntity>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="TodoTaskStatusEntity"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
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
