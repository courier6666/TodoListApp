using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models;

public class TodoListEditorModel
{
    public long TodoListId { get; set; }

    public long UserId { get; set; }

    public virtual TodoListModel TodoList { get; set; } = default!;
}
