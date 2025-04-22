using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;

/// <summary>
/// Configures the entity settings for <see cref="TodoTaskTagEntity"/>.
/// </summary>
public class TodoTaskTagEntityConfiguration : IEntityTypeConfiguration<TodoTaskTagEntity>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="TodoTaskTagEntity"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<TodoTaskTagEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(t => t.Id);

        _ = builder.Property(t => t.TagName).
                HasMaxLength(100).
                IsRequired();

        _ = builder.HasIndex(t => t.TagName).
                IsUnique();

        _ = builder.HasMany(t => t.Tasks).
                WithMany(t => t.Tags);
    }
}
