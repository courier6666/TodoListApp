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

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Provides methods for interacting with the TodoTaskTag API endpoints.
/// </summary>
public class TodoTaskTagWebApiService : ITodoTaskTagWebApiService
{
    private const string BaseResourceUrl = "todotasktags";

    private const string TasksApiBaseResourceUrl = "todotasks";

    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskTagWebApiService"/> class with the specified HTTP client factory.
    /// </summary>
    /// <param name="clientFactory">The factory used to create the HTTP client.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="clientFactory"/> is null.</exception>
    public TodoTaskTagWebApiService(IHttpClientFactory clientFactory)
    {
        ArgumentNullException.ThrowIfNull(clientFactory);

        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

    /// <summary>
    /// Asynchronously adds a new TodoTaskTag to the API.
    /// </summary>
    /// <param name="model">The TodoTaskTag model to be added.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    public async Task<Result> AddAsync(TodoTaskTag model, CancellationToken? token = null)
    {
        var apiModel = model.MapToTodoTaskTagWebApiModel();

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
            return Result.Failure((int)response.StatusCode, "You are not authorized to add task tag!");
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
    /// Asynchronously adds an existing TodoTaskTag to a specific TodoTask in the API.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the TodoTaskTag to be added.</param>
    /// <param name="todoTaskId">The ID of the TodoTask to which the tag will be added.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        using StringContent jsonContent =
            new StringContent(string.Empty);

        using HttpResponseMessage response = await this.httpClient.PostAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/{BaseResourceUrl}/{todoTaskTagId}"), jsonContent, token ?? CancellationToken.None);

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return Result.Failure((int)response.StatusCode, "You are not authorized to add existing tag to todo task!");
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
    /// Asynchronously adds a new tag to a specific TodoTask in the API.
    /// </summary>
    /// <param name="todoTaskTag">The TodoTaskTag model to be added.</param>
    /// <param name="todoTaskId">The ID of the TodoTask to which the tag will be added.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null)
    {
        var apiModel = todoTaskTag.MapToTodoTaskTagWebApiModel();

        using StringContent jsonContent =
            new StringContent(
                JsonSerializer.Serialize(apiModel),
                Encoding.UTF8,
                "application/json");

        using HttpResponseMessage response = await this.httpClient.PostAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/{BaseResourceUrl}"), jsonContent, token ?? CancellationToken.None);

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return Result.Failure((int)response.StatusCode, "You are not authorized to add new tag to todo task!");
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
    /// Asynchronously deletes a TodoTaskTag from the API by its ID.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to be deleted.</param>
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
            return Result.Failure((int)response.StatusCode, "You are not authorized to delete tag to todo task!");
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
    /// Asynchronously retrieves all tags assigned to a specific TodoTask.
    /// </summary>
    /// <param name="taskId">The ID of the TodoTask for which the tags will be retrieved.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the list of assigned TodoTaskTags, or an error message if the operation fails.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTaskTag>>> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{taskId}/{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTaskTag>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskTagWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskTag>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves all available TodoTaskTags from the API.
    /// </summary>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the list of TodoTaskTags, or an error message if the operation fails.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTaskTag>>> GetAsync(CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTaskTag>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskTagWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskTag>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a page of TodoTaskTags from the API.
    /// </summary>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the paged TodoTaskTags, or an error message if the operation fails.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<PagingInfo<TodoTaskTag>>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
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
            return await response.ProccessBadRequestAsync<PagingInfo<TodoTaskTag>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<PagingInfo<TodoTaskTagWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<PagingInfo<TodoTaskTag>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.MapTo(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a TodoTaskTag by its ID from the API.
    /// </summary>
    /// <param name="id">The ID of the TodoTaskTag to retrieve.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the TodoTaskTag, or an error message if the operation fails.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<TodoTaskTag>> GetByIdAsync(long id, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<TodoTaskTag>(token);
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoTaskTagWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize API response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<TodoTaskTag>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
        }

        return ResultFactory.Success(
            apiResponse.Data!.MapToTodoTaskTag(),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a TodoTaskTag by its tag name from the API.
    /// </summary>
    /// <param name="tagName">The name of the tag to retrieve.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the TodoTaskTag, or an error message if the operation fails.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<TodoTaskTag>> GetByTagNameAsync(string tagName, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/byname/{tagName}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<TodoTaskTag>(token);
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoTaskTagWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize API response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<TodoTaskTag>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
        }

        return ResultFactory.Success(
            apiResponse.Data!.MapToTodoTaskTag(),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves unassigned TodoTaskTags for a given task from the API.
    /// </summary>
    /// <param name="taskId">The ID of the task for which unassigned tags are to be retrieved.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the unassigned TodoTaskTags, or an error message if the operation fails.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTaskTag>>> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{taskId}/{BaseResourceUrl}/unassigned"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTaskTag>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskTagWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskTag>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously removes a tag from a TodoTask using the provided IDs.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the TodoTaskTag to be removed.</param>
    /// <param name="todoTaskId">The ID of the TodoTask from which the tag will be removed.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response = await this.httpClient.DeleteAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/{BaseResourceUrl}/{todoTaskTagId}"), token ?? CancellationToken.None);

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return Result.Failure((int)response.StatusCode, "You are not authorized to remove tag from task!");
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
    /// Asynchronously updates a TodoTaskTag with the provided model.
    /// </summary>
    /// <param name="model">The updated TodoTaskTag model.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> UpdateAsync(TodoTaskTag model, CancellationToken? token = null)
    {
        var apiModel = model.MapToTodoTaskTagWebApiModel();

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
            return Result.Failure((int)response.StatusCode, "You are not authorized to update task tag!");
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
