using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.Services
{
    public class TodoListWebApiService : ITodoListWebApiService
    {
        private const string BaseUrl = "todolists";

        private readonly HttpClient httpClient;

        public TodoListWebApiService(IHttpClientFactory clientFactory)
        {
            this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
        }

        public async Task<Result> AddAsync(TodoList model)
        {
            var apiModel = model.MapToTodoListWebApiModel();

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

            return Result<IEnumerable<TodoList>>.Success(
                todoListWebApiModels.Select(t => t.MapToTodoList()),
                (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoList>>> GetAtPageAsync(int page, int pageLength)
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

            return Result<PagingInfo<TodoList>>.Success(
                pagedTodoLists.MapTo(t => t.MapToTodoList()),
                (int)response.StatusCode);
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

            return Result<TodoList>.Success(todoListWebApiModel.MapToTodoList(), (int)response.StatusCode);
        }

        public async Task<Result<TodoList>> GetByIdWithTasksAsync(long todoListId)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync($"{BaseUrl}/{todoListId}/with-tasks");

            if (!response.IsSuccessStatusCode)
            {
                return Result<TodoList>.Failure((int)response.StatusCode, response.ToString());
            }

            var todoListWebApiModel = await response.Content.ReadFromJsonAsync<TodoListWebApiModel>();

            if (todoListWebApiModel is null)
            {
                throw new InvalidOperationException("Failed to deserialize a todo list!");
            }

            return Result<TodoList>.Success(todoListWebApiModel.MapToTodoList(), (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoTask>>> GetPaginatedTodoTasksOfTodoListByIdAsync(long todoListId, int page, int pageLength)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

            using HttpResponseMessage response =
                await this.httpClient.GetAsync($"{BaseUrl}/{todoListId}/todotasks?page={page}&pageLength={pageLength}");

            if (!response.IsSuccessStatusCode)
            {
                return Result<PagingInfo<TodoTask>>.Failure((int)response.StatusCode, response.ToString());
            }

            var pagedTodoTaskWebApiModels = await response.Content.
                ReadFromJsonAsync<PagingInfo<TodoTaskWebApiModel>>();

            if (pagedTodoTaskWebApiModels is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo task of a list!");
            }

            return Result<PagingInfo<TodoTask>>.Success(
                pagedTodoTaskWebApiModels.MapTo(t => t.MapToTodoTask()),
                (int)response.StatusCode);
        }

        public async Task<Result<IEnumerable<TodoTask>>> GetTodoTasksOfTodoListByIdAsync(long todoListId)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync($"{BaseUrl}/{todoListId}/todotasks");

            if (!response.IsSuccessStatusCode)
            {
                return Result<IEnumerable<TodoTask>>.Failure((int)response.StatusCode, response.ToString());
            }

            var todoTaskWebApiModels = await response.Content.
                ReadFromJsonAsync<IEnumerable<TodoTaskWebApiModel>>();

            if (todoTaskWebApiModels is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo task of todo list!");
            }

            return Result<IEnumerable<TodoTask>>.Success(
                todoTaskWebApiModels.Select(t => t.MapToTodoTask()),
                (int)response.StatusCode);
        }

        public async Task<Result> UpdateAsync(TodoList model)
        {
            var apiModel = model.MapToTodoListWebApiModel();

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
