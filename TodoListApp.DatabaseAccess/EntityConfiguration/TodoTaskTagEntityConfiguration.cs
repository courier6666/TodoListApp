using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoTaskTagEntityConfiguration : IEntityTypeConfiguration<TodoTaskTagEntity>
{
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
