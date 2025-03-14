namespace TodoListApp.WebApi.Services.Models
{
    public class TodoList : ServiceModel
    {
        public string Title { get; set; } = default!;

        public string Description { get; set; } = default!;
    }
}
