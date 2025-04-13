namespace TodoListApp.DatabaseAccess.Entities;
public class TodoListEntity : Entity
{
    public TodoListEntity()
    {
    }

    public TodoListEntity(long id)
        : base(id)
    {
    }

    public string Title { get; set; } = default!;

    public string Description { get; set; } = default!;

    public long AuthorId { get; set; }

    public virtual ICollection<TodoTaskEntity> Tasks { get; set; } = default!;

    public virtual ICollection<TodoListEditorEntity> Editors { get; set; } = default!;
}
