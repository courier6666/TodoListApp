using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoTaskStatusEntityConfiguration : IEntityTypeConfiguration<TodoTaskStatusEntity>
{
    public void Configure(EntityTypeBuilder<TodoTaskStatusEntity> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.StatusName).
            IsRequired();

        builder.HasIndex(t => t.StatusName).
            IsUnique();

        builder.Property(t => t.StatusName).
            HasMaxLength(64);
    }
}
