namespace TodoListApp.WebApp.Models.Api
{
    public class TodoTaskTagWebApiModel : ApiModel
    {
        public string TagName { get; set; } = default!;

        public IEnumerable<TodoTaskWebApiModel>? Tasks { get; set; } = default!;
    }
}
