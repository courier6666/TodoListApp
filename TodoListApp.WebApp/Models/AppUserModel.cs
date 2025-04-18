namespace TodoListApp.WebApp.Models;

public class AppUserModel
{
    public long Id { get; set; }

    public string UserName { get; set; } = default!;

    public string FirstName { get; set; } = default!;

    public string LastName { get; set; } = default!;

    public string FullName => this.FirstName + " " + this.LastName;
}
