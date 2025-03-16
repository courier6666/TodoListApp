using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models;
public class TodoTask : ServiceModel
{
    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public DateTime CreatedDate { get; set; } = default!;

    public DateTime TaskDueDate { get; set; } = default!;

    public long StatusId { get; set; }

    public TodoTaskStatus Status { get; set; } = default!;

    public long? AssigneeId { get; set; }

    public long TodoListId { get; set; }

    public TodoList TodoList { get; set; } = default!;

    public bool IsOverDue { get; set; }
}
