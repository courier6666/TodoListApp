namespace TodoListApp.DatabaseAccess.Entities;
public abstract class Entity
{
    protected Entity(long id = 0)
    {
        this.Id = id;
    }

    public long Id { get; set; }
}
