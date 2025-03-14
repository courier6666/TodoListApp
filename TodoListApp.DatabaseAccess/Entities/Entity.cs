namespace TodoListApp.DatabaseAccess.Entities;
public abstract class Entity(long id = 0)
{
    public long Id { get; set; } = id;
}
