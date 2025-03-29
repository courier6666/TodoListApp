using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApp.Models.Api;
public class TodoTaskCommentWebApiModel : ApiModel
{
    public string Content { get; set; } = default!;

    public DateTime? CreatedAt { get; set; } = default!;

    public long TaskId { get; set; }

    public TodoTaskWebApiModel Task { get; set; } = default!;

    public long AuthorId { get; set; }
}
