using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers
{
    public class TodoTaskTagController : Controller
    {
        private readonly int pageSize = 30;

        private readonly ITodoTaskTagWebApiService todoTaskTagWebApiService;

        public TodoTaskTagController(ITodoTaskTagWebApiService todoTaskTagWebApiService)
        {
            this.todoTaskTagWebApiService = todoTaskTagWebApiService;
        }

        //[HttpGet]
        //[Route("TodoTask/{taskId:long}/Tags")]
        //public async Task<IActionResult> TaskTags(long taskId)
        //{

        //}
    }
}
