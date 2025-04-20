using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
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
    public class TodoTaskCommentWebApiService : ITodoTaskCommentWebApiService
    {
        private const string BaseResourceUrl = "todotaskcomments";

        private const string TasksApiBaseResourceUrl = "todotasks";

        private readonly HttpClient httpClient;

        public TodoTaskCommentWebApiService(IHttpClientFactory clientFactory)
        {
            this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
        }

        public async Task<Result> AddAsync(TodoTaskComment model, CancellationToken? token = null)
        {
            var apiModel = model.MapTodoTaskCommentWebApiModel();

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
                return Result.Failure((int)response.StatusCode, "You are not authorized to add comment!");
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
                return Result.Failure((int)response.StatusCode, "You are not authorized to delete comment!");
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

        public async Task<Result<IEnumerable<TodoTaskComment>>> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/comments"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<IEnumerable<TodoTaskComment>>(token);
            }

            var apiResponse = await response.Content.
                ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskCommentWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoTaskComment>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
            }

            return ResultFactory.Success(
                apiResponse.Data!.Select(t => t.MapToTodoTaskComment()),
                (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoTaskComment>>> GetAllCommentsForTaskPaginatedAsync(long todoTaskId, int page, int pageLength, CancellationToken? token = null)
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
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/comments?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<PagingInfo<TodoTaskComment>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<PagingInfo<TodoTaskCommentWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoTaskComment>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapTo(t => t.MapToTodoTaskComment()),
                (int)response.StatusCode);
        }

        public async Task<Result<IEnumerable<TodoTaskComment>>> GetAsync(CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<IEnumerable<TodoTaskComment>>(token);
            }

            var apiResponse = await response.Content.
                ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskCommentWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize api response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoTaskComment>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
            }

            return ResultFactory.Success(
                apiResponse.Data!.Select(t => t.MapToTodoTaskComment()),
                (int)response.StatusCode);
        }

        public async Task<Result<PagingInfo<TodoTaskComment>>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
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
                return await response.ProccessBadRequestAsync<PagingInfo<TodoTaskComment>>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<PagingInfo<TodoTaskCommentWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoTaskComment>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapTo(t => t.MapToTodoTaskComment()),
                (int)response.StatusCode);
        }

        public async Task<Result<TodoTaskComment>> GetByIdAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<TodoTaskComment>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoTaskCommentWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<TodoTaskComment>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapToTodoTaskComment(),
                (int)response.StatusCode);
        }

        public async Task<Result<TodoTaskComment>> GetByIdWithTodoTaskAndListAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}/with-task-and-todolist"), token ?? CancellationToken.None);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.ProccessBadRequestAsync<TodoTaskComment>(token);
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoTaskCommentWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (apiResponse is null)
            {
                throw new InvalidOperationException("Failed to deserialize API response!");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<TodoTaskComment>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
            }

            return ResultFactory.Success(
                apiResponse.Data!.MapToTodoTaskCommentWithTaskAndList(),
                (int)response.StatusCode);
        }

        public async Task<Result> UpdateAsync(TodoTaskComment model, CancellationToken? token = null)
        {
            var apiModel = model.MapTodoTaskCommentWebApiModel();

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

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result.Failure((int)response.StatusCode, "You are not authorized to update comment!");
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
    }
}
