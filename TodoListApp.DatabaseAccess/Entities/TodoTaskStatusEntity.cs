namespace TodoListApp.DatabaseAccess.Entities;
public class TodoTaskStatusEntity : Entity
{
    public TodoTaskStatusEntity()
    {
    }

    public TodoTaskStatusEntity(long id)
        : base(id)
    {
    }

    public string StatusName { get; set; } = default!;
}
