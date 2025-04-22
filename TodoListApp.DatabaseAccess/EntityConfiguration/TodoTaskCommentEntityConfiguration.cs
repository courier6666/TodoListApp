using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;

/// <summary>
/// Configures the entity settings for <see cref="TodoTaskCommentEntity"/>.
/// </summary>
public class TodoTaskCommentEntityConfiguration : IEntityTypeConfiguration<TodoTaskCommentEntity>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="TodoTaskCommentEntity"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<TodoTaskCommentEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(e => e.Id);

        _ = builder.Property(c => c.Content).
                HasMaxLength(1024).
                IsRequired();

        _ = builder.Property(c => c.CreatedAt).
                IsRequired();

        _ = builder.Property(c => c.TaskId).
                IsRequired();

        _ = builder.HasOne(c => c.Task).
                WithMany(t => t.Comments);
    }
}
