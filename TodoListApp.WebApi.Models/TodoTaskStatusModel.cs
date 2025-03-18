using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

public class TodoTaskStatusModel
{
    public long? Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string Status { get; set; } = default!;
}
