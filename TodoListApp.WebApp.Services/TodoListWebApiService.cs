using System.Net.Http;
using System.Text;
using System.Text.Json;
using TodoListApp.Shared.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Services
{
    public class TodoListWebApiService : ITodoListWebApiService
    {
        private readonly HttpClient httpClient;
        private const string BaseUrl = "todolists";

        public TodoListWebApiService(IHttpClientFactory clientFactory)
        {
            this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
        }

        public async Task AddAsync(TodoList model)
        {
            var apiModel = new TodoListWebApiModel()
            {
                Id = model.Id, Title = model.Title, Description = model.Description,
            };

            using StringContent jsonContent =
                new StringContent(
                    JsonSerializer.Serialize(apiModel),
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response = await this.httpClient.PostAsync($"{BaseUrl}", jsonContent);
        }

        public Task DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<TodoList>> GetAsync()
        {
            throw new NotImplementedException();
        }

        public Task<PagingInfo<TodoList>> GetAtPage(int page, int pageLength)
        {
            throw new NotImplementedException();
        }

        public async Task<TodoList> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(TodoList model)
        {
            throw new NotImplementedException();
        }
    }
}
