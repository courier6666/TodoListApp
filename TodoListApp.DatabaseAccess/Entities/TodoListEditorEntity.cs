using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.DatabaseAccess.Entities;
public class TodoListEditorEntity
{
    public long TodoListId { get; set; }

    public long UserId { get; set; }

    public virtual TodoListEntity TodoList { get; set; } = default!;
}
