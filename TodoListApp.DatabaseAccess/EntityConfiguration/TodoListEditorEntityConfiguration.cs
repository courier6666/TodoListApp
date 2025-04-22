using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;

/// <summary>
/// Configures the entity settings for <see cref="TodoListEditorEntity"/>.
/// </summary>
public class TodoListEditorEntityConfiguration : IEntityTypeConfiguration<TodoListEditorEntity>
{
    /// <summary>
    /// Configures the properties and relationships of the <see cref="TodoListEditorEntity"/> entity.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<TodoListEditorEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(e => new { e.TodoListId, e.UserId });
    }
}
