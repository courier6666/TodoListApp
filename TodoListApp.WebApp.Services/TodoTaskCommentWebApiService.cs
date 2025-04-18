using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;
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

            return Result.Failure((int)response.StatusCode, response.ToString());
        }

        public async Task<Result> DeleteAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response = await this.httpClient.DeleteAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success((int)response.StatusCode);
            }

            return Result.Failure((int)response.StatusCode, response.ToString());
        }

        public async Task<Result<IEnumerable<TodoTaskComment>>> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/comments"), token ?? CancellationToken.None);

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoTaskComment>>((int)response.StatusCode, response.ToString());
            }

            var todoTaskComments = await response.Content.
                ReadFromJsonAsync<IEnumerable<TodoTaskCommentWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (todoTaskComments is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo task comments");
            }

            return ResultFactory.Success(
                todoTaskComments.Select(c => c.MapToTodoTaskComment()),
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

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoTaskComment>>((int)response.StatusCode, response.ToString());
            }

            var pagedTodoTaskComments = await response.Content.
                ReadFromJsonAsync<PagingInfo<TodoTaskCommentWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (pagedTodoTaskComments is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo task comments");
            }

            return ResultFactory.Success(
                pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskComment()),
                (int)response.StatusCode);
        }

        public async Task<Result<IEnumerable<TodoTaskComment>>> GetAsync(CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<IEnumerable<TodoTaskComment>>((int)response.StatusCode, response.ToString());
            }

            var todoTaskComments = await response.Content.
                ReadFromJsonAsync<IEnumerable<TodoTaskCommentWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (todoTaskComments is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo task comments");
            }

            return ResultFactory.Success(
                todoTaskComments.Select(c => c.MapToTodoTaskComment()),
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

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<PagingInfo<TodoTaskComment>>((int)response.StatusCode, response.ToString());
            }

            var pagedTodoTaskComments = await response.Content.
                ReadFromJsonAsync<PagingInfo<TodoTaskCommentWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

            if (pagedTodoTaskComments is null)
            {
                throw new InvalidOperationException("Failed to deserialize a collection of todo task comments");
            }

            return ResultFactory.Success(
                pagedTodoTaskComments.MapTo(c => c.MapToTodoTaskComment()),
                (int)response.StatusCode);
        }

        public async Task<Result<TodoTaskComment>> GetByIdAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<TodoTaskComment>((int)response.StatusCode, response.ToString());
            }

            var todoTaskCommentWebApiModel = await response.Content.ReadFromJsonAsync<TodoTaskCommentWebApiModel>(cancellationToken: token ?? CancellationToken.None);

            if (todoTaskCommentWebApiModel is null)
            {
                throw new InvalidOperationException("Failed to deserialize a todo task tag!");
            }

            return ResultFactory.Success(todoTaskCommentWebApiModel.MapToTodoTaskComment(), (int)response.StatusCode);
        }

        public async Task<Result<TodoTaskComment>> GetByIdWithTodoTaskAndListAsync(long id, CancellationToken? token = null)
        {
            using HttpResponseMessage response =
                await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}/with-task-and-todolist"), token ?? CancellationToken.None);

            if (!response.IsSuccessStatusCode)
            {
                return ResultFactory.Failure<TodoTaskComment>((int)response.StatusCode, response.ToString());
            }

            var todoTaskCommentWebApiModel = await response.Content.ReadFromJsonAsync<TodoTaskCommentWebApiModel>(cancellationToken: token ?? CancellationToken.None);

            if (todoTaskCommentWebApiModel is null)
            {
                throw new InvalidOperationException("Failed to deserialize a todo task tag!");
            }

            return ResultFactory.Success(todoTaskCommentWebApiModel.MapToTodoTaskCommentWithTaskAndList(), (int)response.StatusCode);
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

            return Result.Failure((int)response.StatusCode, response.ToString());
        }
    }
}
