using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;
using TodoListApp.WebApp.Services.Extensions;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.Services
{
    public class TodoListWebApiService : ITodoListWebApiService
    {
        private const string BaseResourceUrl = "todolists";

        private const string EditorsResourceUrl = "editors";

        private readonly HttpClient httpClient;

        public TodoListWebApiService(IHttpClientFactory clientFactory)
        {
            ArgumentNullException.ThrowIfNull(clientFactory);

            this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");

            ArgumentNullException.ThrowIfNull(this.httpClient);
        }

        public async Task<Result> AddAsync(TodoList model, CancellationToken? token = null)
        {
            var apiModel = model.MapToTodoListWebApiModel();

            using StringContent jsonContent =
                new StringContent(
                    JsonSerializer.Serialize(apiModel),
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response = await this.httpClient.PostAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), jsonContent, token ?? CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result.Failure((int)response.StatusCode, "You are not authorized to add todo list!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
        }

        public async Task<Result> DeleteAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response = await this.httpClient.DeleteAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result.Failure((int)response.StatusCode, "You are not authorized to delete this todo list!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
        }

        public async Task<Result<IEnumerable<TodoList>>> GetAsync(CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<IEnumerable<TodoList>>(token);
            }

            var apiResponse = await response.Content.
                ReadFromJsonAsync<ApiResponse<IEnumerable<TodoListWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoList>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
            }

            return ResultFactory.Success(
                apiResponse.Data!.Select(t => t.MapToTodoList()),
                (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoList>>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<PagingInfo<TodoList>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<PagingInfo<TodoListWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoList>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapTo(t => t.MapToTodoList()),
                (int)response.StatusCode);
        }

        public async Task<Result<TodoList>> GetByIdAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<TodoList>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoListWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<TodoList>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapToTodoList(),
                (int)response.StatusCode);
        }

        public async Task<Result<TodoList>> GetByIdWithTasksAsync(long todoListId, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/with-tasks"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<TodoList>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoListWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<TodoList>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapToTodoList(),
                (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoTask>>> GetPaginatedTodoTasksOfTodoListByIdAsync(long todoListId, int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/todotasks?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<PagingInfo<TodoTask>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<PagingInfo<TodoTaskWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoTask>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapTo(t => t.MapToTodoTask()),
                (int)response.StatusCode);
        }

        public async Task<Result<IEnumerable<TodoTask>>> GetTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/todotasks"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<IEnumerable<TodoTask>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoTask>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.Select(t => t.MapToTodoTask()),
                (int)response.StatusCode);
        }

        public async Task<Result> UpdateAsync(TodoList model, CancellationToken? token = null)
        {
            var apiModel = model.MapToTodoListWebApiModel();

            using StringContent jsonContent =
                new StringContent(
                    JsonSerializer.Serialize(apiModel),
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response = await this.httpClient.PutAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{apiModel.Id}"), jsonContent, token ?? CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync(token);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result.Failure((int)response.StatusCode, "You are not authorized to update this todo list!");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
        }

        public async Task<Result> AddEditorToTodoListAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            using StringContent jsonContent =
                new StringContent(
                    string.Empty,
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response = await this.httpClient.PostAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/{EditorsResourceUrl}/{userId}"), jsonContent, token ?? CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync(token);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result.Failure((int)response.StatusCode, "You are not authorized to add editors to this todo list!");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
        }

        public async Task<Result> RemoveEditorFromTodoListAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            using HttpResponseMessage response = await this.httpClient.DeleteAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/{EditorsResourceUrl}/{userId}"), token ?? CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync(token);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result.Failure((int)response.StatusCode, "You are not authorized to remove editors from this todo list!");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
        }

        public async Task<Result<bool>> IsAllowedToEditListByUserAsync(long todoListId, long userId, CancellationToken? token = null)
        {
            using HttpResponseMessage response = await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/{EditorsResourceUrl}/is-editor?userId={userId}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return ResultFactory.Failure<bool>((int)response.StatusCode, "You are not authorized to add editors to this todo list!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<bool>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<bool>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!,
                (int)response.StatusCode);
        }

        public async Task<Result<Dictionary<long, bool>>> AreAllowedToEditListByUsersAsync(long todoListId, long[] userIds, CancellationToken? token = null)
        {
            string userIdsQuery = string.Join("&", userIds.Select((userId, index) => $"userIds[{index}]={userId}"));

            using HttpResponseMessage response = await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/{EditorsResourceUrl}/are-editors?{userIdsQuery}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<Dictionary<long, bool>>(token);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return ResultFactory.Failure<Dictionary<long, bool>>((int)response.StatusCode, "You are not authorized to add editors to this todo list!");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<Dictionary<long, bool>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<Dictionary<long, bool>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!,
                (int)response.StatusCode);
        }

        public async Task<Result<IEnumerable<TodoList>>> GetAllOfUserByIdAsync(long userId, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/of-user/{userId}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<IEnumerable<TodoList>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<TodoListWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoList>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.Select(t => t.MapToTodoList()),
                (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoList>>> GetAllOfUserByIdPaginatedAsync(long userId, int page, int pageLength, CancellationToken? token = null)
        {
            if (page <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            if (pageLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
            }

            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/of-user/{userId}?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<PagingInfo<TodoList>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<PagingInfo<TodoListWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoList>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapTo(t => t.MapToTodoList()),
                (int)response.StatusCode);
        }

        public async Task<Result<long[]>> GetEditorsOfTodoListByIdAsync(long todoListId, CancellationToken? token = null)
        {
            using HttpResponseMessage response = await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{todoListId}/{EditorsResourceUrl}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return ResultFactory.Failure<long[]>((int)response.StatusCode, "You are not authorized to add editors to this todo list!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<long[]>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<long[]>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<long[]>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!,
                (int)response.StatusCode);
        }

    }
}
