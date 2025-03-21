namespace TodoListApp.WebApp.Models.Api
{
    public class TodoTaskTagWebApiModel : ApiModel
    {
        public string TagName { get; set; } = default!;

        public ICollection<TodoTaskWebApiModel>? Tasks { get; set; } = default!;
    }
}
