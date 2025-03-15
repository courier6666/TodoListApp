using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.DatabaseAccess.Entities;
public class TodoListEntity : Entity
{
    public TodoListEntity() { }

    public TodoListEntity(long id)
        : base(id) { }

    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public virtual ICollection<TodoTaskEntity> Tasks { get; set; } = default!;
}
