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
    /// Service for interacting with the to-do List Web API, including operations related to to-do lists and editors.
    /// </summary>
    public class TodoListWebApiService : ITodoListWebApiService
    {
        private const string BaseResourceUrl = "todolists";
        private const string EditorsResourceUrl = "editors";

        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListWebApiService"/> class.
        /// </summary>
        /// <param name="clientFactory">The factory used to create the HTTP client for API communication.</param>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="clientFactory"/> is null.</exception>
        public TodoListWebApiService(IHttpClientFactory clientFactory)
        {
            ArgumentNullException.ThrowIfNull(clientFactory);

            this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");

            ArgumentNullException.ThrowIfNull(this.httpClient);
        }

        /// <summary>
        /// Asynchronously adds a new to-do list to the API.
        /// </summary>
        /// <param name="model">The to-do list model to be added.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously deletes a to-do list by its ID.
        /// </summary>
        /// <param name="id">The ID of the to-do list to delete.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves a list of to-do lists from the API.
        /// </summary>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a list of to-do lists or an error message.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do lists from the API.
        /// </summary>
        /// <param name="page">The page number to retrieve.</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a paginated list of to-do lists or an error message.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or page length is less than or equal to zero.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves a to-do list by its identifier from the API.
        /// </summary>
        /// <param name="id">The identifier of the to-do list to retrieve.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the to-do list or an error message.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves a to-do list by its identifier, including related tasks, from the API.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list to retrieve along with its tasks.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the to-do list with tasks or an error message.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do tasks for a specific to-do list by its identifier from the API.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list to retrieve tasks for.</param>
        /// <param name="page">The page number for pagination.</param>
        /// <param name="pageLength">The number of items per page for pagination.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the paginated list of to-do tasks or an error message.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or page length is less than or equal to zero.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves all to-do tasks for a specific to-do list by its identifier from the API.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list to retrieve tasks for.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the list of to-do tasks or an error message.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously updates an existing to-do list by sending the provided model to the API.
        /// </summary>
        /// <param name="model">The to-do list model with updated information to send to the API.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the update operation, including status code and error message if applicable.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously adds a user as an editor to a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list to which the editor will be added.</param>
        /// <param name="userId">The identifier of the user to be added as an editor.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the operation, including status code and error message if applicable.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously removes a user as an editor from a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list from which the editor will be removed.</param>
        /// <param name="userId">The identifier of the user to be removed as an editor.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating the success or failure of the operation, including status code and error message if applicable.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously checks if a user is allowed to edit a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list to check.</param>
        /// <param name="userId">The identifier of the user to check.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating whether the user is allowed to edit the to-do list, including status code and error message if applicable.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously checks if a list of users are allowed to edit a specific to-do list.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list to check.</param>
        /// <param name="userIds">An array of user identifiers to check.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a dictionary mapping user IDs to a boolean indicating whether each user is allowed to edit the to-do list.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves all to-do lists associated with a specific user.
        /// </summary>
        /// <param name="userId">The identifier of the user whose to-do lists are to be retrieved.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of to-do lists associated with the specified user.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves a paginated list of to-do lists associated with a specific user.
        /// </summary>
        /// <param name="userId">The identifier of the user whose to-do lists are to be retrieved.</param>
        /// <param name="page">The page number to retrieve.</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the paginated list of to-do lists for the specified user.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength values are less than or equal to zero.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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

        /// <summary>
        /// Asynchronously retrieves the editors of a specific to-do list by its identifier.
        /// </summary>
        /// <param name="todoListId">The identifier of the to-do list whose editors are to be retrieved.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the array of editor identifiers for the specified to-do list.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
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
