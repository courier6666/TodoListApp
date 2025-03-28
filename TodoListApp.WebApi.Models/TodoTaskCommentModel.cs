using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models;
public class TodoTaskCommentModel
{
    public long? Id { get; set; }

    [Required]
    [MaxLength(1024)]
    public string Content { get; set; } = default!;

    public DateTime? CreatedAt { get; set; }

    [Required]
    public long TaskId { get; set; }

    public TodoTaskModel? Task { get; set; }

    public long AuthorId { get; set; }
}
