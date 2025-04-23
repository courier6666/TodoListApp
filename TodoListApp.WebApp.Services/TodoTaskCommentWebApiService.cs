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
    /// <summary>
    /// Provides methods for interacting with the to-do Task Comment resources of the to-do List Web API.
    /// </summary>
    public class TodoTaskCommentWebApiService : ITodoTaskCommentWebApiService
    {
        private const string BaseResourceUrl = "todotaskcomments";

        private const string TasksApiBaseResourceUrl = "todotasks";

        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskCommentWebApiService"/> class.
        /// </summary>
        /// <param name="clientFactory">The factory used to create an <see cref="HttpClient"/> instance configured for the to-do List Web API.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="clientFactory"/> is null.</exception>
        public TodoTaskCommentWebApiService(IHttpClientFactory clientFactory)
        {
            ArgumentNullException.ThrowIfNull(clientFactory);

            this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
        }

        /// <summary>
        /// Adds a new to-do task comment by sending a POST request to the Web API.
        /// </summary>
        /// <param name="model">The <see cref="TodoTaskComment"/> model representing the comment to add.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Result"/> indicating the success or failure of the operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Deletes a to-do task comment by its ID by sending a DELETE request to the Web API.
        /// </summary>
        /// <param name="id">The ID of the to-do task comment to delete.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Result"/> indicating the success or failure of the operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Retrieves all comments associated with a specific to-do task by sending a GET request to the Web API.
        /// </summary>
        /// <param name="todoTaskId">The ID of the to-do task for which to retrieve comments.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing an <see cref="IEnumerable{TodoTaskComment}"/> if successful,
        /// or an error result if the request fails.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Retrieves paginated comments for a specific to-do task by sending a GET request to the Web API.
        /// </summary>
        /// <param name="todoTaskId">The ID of the to-do task for which to retrieve paginated comments.</param>
        /// <param name="page">The page number to retrieve. Must be greater than 0.</param>
        /// <param name="pageLength">The number of items per page. Must be greater than 0.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing <see cref="PagingInfo{TodoTaskComment}"/> if successful,
        /// or an error result if the request fails.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to 0.
        /// </exception>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Retrieves all to-do task comments from the Web API.
        /// </summary>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing an <see cref="IEnumerable{TodoTaskComment}"/> if successful,
        /// or an error result if the request fails.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Retrieves a paginated list of to-do task comments from the Web API.
        /// </summary>
        /// <param name="page">The page number to retrieve. Must be greater than 0.</param>
        /// <param name="pageLength">The number of items per page. Must be greater than 0.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing <see cref="PagingInfo{TodoTaskComment}"/> if successful,
        /// or an error result if the request fails.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to 0.
        /// </exception>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Retrieves a specific to-do task comment by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the to-do task comment.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing the <see cref="TodoTaskComment"/> if successful,
        /// or an error result if the request fails.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Retrieves a specific to-do task comment along with its related to-do task and to-do list by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the to-do task comment.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing the <see cref="TodoTaskComment"/> with associated task and list if successful,
        /// or an error result if the request fails.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Updates an existing to-do task comment using the provided model.
        /// </summary>
        /// <param name="model">The <see cref="TodoTaskComment"/> model containing updated comment information.</param>
        /// <param name="token">An optional <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="Result"/> indicating the success or failure of the update operation,
        /// including the HTTP status code and an optional error message.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when the API response cannot be deserialized.</exception>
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
