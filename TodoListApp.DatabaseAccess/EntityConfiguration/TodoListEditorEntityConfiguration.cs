using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.DatabaseAccess.Entities;

namespace TodoListApp.DatabaseAccess.EntityConfiguration;
public class TodoListEditorEntityConfiguration : IEntityTypeConfiguration<TodoListEditorEntity>
{
    public void Configure(EntityTypeBuilder<TodoListEditorEntity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.HasKey(e => new { e.TodoListId, e.UserId });
    }
}
