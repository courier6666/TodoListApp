using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoTaskCommentEntityConfiguration : IEntityTypeConfiguration<TodoTaskCommentEntity>
{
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
