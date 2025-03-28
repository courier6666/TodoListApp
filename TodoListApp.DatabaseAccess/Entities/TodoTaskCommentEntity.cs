using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.DatabaseAccess.Entities;
public class TodoTaskCommentEntity : Entity
{
    public TodoTaskCommentEntity()
    {
    }

    public TodoTaskCommentEntity(long id)
        : base(id)
    {
    }

    public string Content { get; set; } = default!;

    public long TaskId { get; set; }

    public TodoTaskEntity Task { get; set; }

    public long AuthorId { get; set; }
}
