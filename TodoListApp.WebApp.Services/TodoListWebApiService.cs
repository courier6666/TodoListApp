using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Paging;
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

        public async Task<Result> AddAsync(TodoList model)
        {
            var apiModel = new TodoListWebApiModel()
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
            };

            using StringContent jsonContent =
                new StringContent(
                    JsonSerializer.Serialize(apiModel),
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response = await this.httpClient.PostAsync($"{BaseUrl}", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            return Result.Failure((int)response.StatusCode, response.ToString());
        }

        public async Task<Result> DeleteAsync(long id)
        {
            using HttpResponseMessage response = await this.httpClient.DeleteAsync($"{BaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            return Result.Failure((int)response.StatusCode, response.ToString());
        }

        public async Task<Result<IEnumerable<TodoList>>> GetAsync()
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync($"{BaseUrl}");

            if (!response.IsSuccessStatusCode)
            {
                return Result<IEnumerable<TodoList>>.Failure((int)response.StatusCode, response.ToString());
            }

            var todoListWebApiModels = await response.Content.
                ReadFromJsonAsync<IEnumerable<TodoListWebApiModel>>();

            if (todoListWebApiModels is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo lists");
            }

            return Result<IEnumerable<TodoList>>.Success(todoListWebApiModels.Select(t => new TodoList()
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
            }), (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoList>>> GetAtPage(int page, int pageLength)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

            using HttpResponseMessage response =
                await this.httpClient.GetAsync($"{BaseUrl}?page={page}&pageLength={pageLength}");

            if (!response.IsSuccessStatusCode)
            {
                return Result<PagingInfo<TodoList>>.Failure((int)response.StatusCode, response.ToString());
            }

            var pagedTodoLists = await response.Content.ReadFromJsonAsync<PagingInfo<TodoListWebApiModel>>();

            if (pagedTodoLists is null)
            {
                throw new InvalidOperationException("Failed to deserialize a paged collection of todo lists");
            }

            return Result<PagingInfo<TodoList>>.Success(pagedTodoLists.MapTo<TodoListWebApiModel, TodoList>(t => new TodoList()
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
            }), (int)response.StatusCode);
        }

        public async Task<Result<TodoList>> GetByIdAsync(long id)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync($"{BaseUrl}/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return Result<TodoList>.Failure((int)response.StatusCode, response.ToString());
            }

            var todoListWebApiModel = await response.Content.ReadFromJsonAsync<TodoListWebApiModel>();

            if (todoListWebApiModel is null)
            {
                throw new InvalidOperationException("Failed to deserialize a todo list!");
            }

            return Result<TodoList>.Success(new TodoList()
            {
                Id = todoListWebApiModel.Id,
                Title = todoListWebApiModel.Title,
                Description = todoListWebApiModel.Description,
            }, (int)response.StatusCode);
        }

        public async Task<Result> UpdateAsync(TodoList model)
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

            using HttpResponseMessage response = await this.httpClient.PutAsync($"{BaseUrl}/{apiModel.Id}", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            return Result.Failure((int)response.StatusCode, response.ToString());
        }
    }
}
