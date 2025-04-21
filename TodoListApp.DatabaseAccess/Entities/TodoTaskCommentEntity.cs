namespace TodoListApp.DatabaseAccess.Entities;
public class TodoTaskCommentEntity : Entity
{
    public TodoTaskCommentEntity()
    {
        this.CreatedAt = DateTime.Now;
    }

    public TodoTaskCommentEntity(long id)
        : base(id)
    {
        this.CreatedAt = DateTime.Now;
    }

    public string Content { get; set; } = default!;

    public DateTime CreatedAt { get; set; }

    public long TaskId { get; set; }

    public TodoTaskEntity Task { get; set; } = default!;

    public long AuthorId { get; set; }
}
