using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoTaskEntityConfiguration : IEntityTypeConfiguration<TodoTaskEntity>
{
    public void Configure(EntityTypeBuilder<TodoTaskEntity> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(e => e.Title).
            HasMaxLength(200).
            IsRequired();

        builder.Property(e => e.Description).
            HasMaxLength(1024).
            IsRequired();

        builder.Property(e => e.AssigneeId).
            IsRequired(false);

        builder.HasOne(t => t.Status).
            WithMany().
            HasForeignKey(t => t.StatusId);

        builder.Property(t => t.StatusId).
            IsRequired();

        builder.Property(t => t.StatusId).
            HasDefaultValue(1);

        builder.ToTable(t => t.HasCheckConstraint("CK_TaskDueDateLargerThanCreateDate", "[TaskDueDate] >= [CreatedDate]"));

        builder.HasOne(t => t.TodoList).
            WithMany(t => t.Tasks).
            HasForeignKey(t => t.TodoListId);
    }
}
