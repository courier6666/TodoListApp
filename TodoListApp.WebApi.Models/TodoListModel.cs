using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

public class TodoListModel
{
    public long? Id { get; set; }

    [MaxLength(200)]
    [Required]
    public string Title { get; set; } = default!;

    [MaxLength(2048)]
    [Required]
    public string Description { get; set; } = default!;

    public long AuthorId { get; set; }

    public IEnumerable<TodoTaskModel>? Tasks { get; set; } = default!;

    public IEnumerable<TodoListEditorModel>? Editors { get; set; } = default!;

    public bool? IsAllowedToEdit { get; set; } = default!;
}
