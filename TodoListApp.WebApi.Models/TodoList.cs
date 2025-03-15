using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models;
public class TodoList : ServiceModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public virtual ICollection<TodoTask> Tasks { get; set; } = default!;
}
