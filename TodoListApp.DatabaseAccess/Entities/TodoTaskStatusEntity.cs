using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.DatabaseAccess.Entities;
public class TodoTaskStatusEntity : Entity
{
    public TodoTaskStatusEntity() { }

    public TodoTaskStatusEntity(long id)
        : base(id) { }

    public string StatusName { get; set; } = default!;
}
