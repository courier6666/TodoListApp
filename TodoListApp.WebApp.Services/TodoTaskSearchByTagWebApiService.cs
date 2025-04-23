using System.Net.Http.Json;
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
/// Provides methods to search for to-do tasks by tag through a Web API.
/// </summary>
public class TodoTaskSearchByTagWebApiService : ITodoTaskSearchByTagWebApiService
{
    private const string BaseResourceUrl = "todotasks";

    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskSearchByTagWebApiService"/> class.
    /// </summary>
    /// <param name="clientFactory">The <see cref="IHttpClientFactory"/> used to create an <see cref="HttpClient"/> for API communication.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="clientFactory"/> is <c>null</c>.</exception>
    public TodoTaskSearchByTagWebApiService(IHttpClientFactory clientFactory)
    {
        ArgumentNullException.ThrowIfNull(clientFactory);

        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

    /// <summary>
    /// Retrieves all to-do tasks associated with a specific tag ID.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the to-do task tag.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a collection of <see cref="TodoTask"/> objects or an error message if the operation fails.</returns>
    public async Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/by-tag-id/{todoTaskTagId}"), token ?? CancellationToken.None);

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
    /// Retrieves a paginated list of to-do tasks associated with a specific tag ID.
    /// </summary>
    /// <param name="todoTaskTagId">The ID of the to-do task tag.</param>
    /// <param name="page">The page number to retrieve. Must be greater than zero.</param>
    /// <param name="pageLength">The number of items per page. Must be greater than zero.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a paginated collection of <see cref="TodoTask"/> objects or an error message if the operation fails.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to zero.</exception>
    public async Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null)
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
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/by-tag-id/{todoTaskTagId}?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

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
    /// Retrieves all to-do tasks associated with a specific tag name.
    /// </summary>
    /// <param name="todoTaskTagName">The name of the to-do task tag.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a collection of <see cref="TodoTask"/> objects or an error message if the operation fails.</returns>
    public async Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/by-tag/{todoTaskTagName}"), token ?? CancellationToken.None);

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
    /// Retrieves a paginated list of to-do tasks associated with a specific tag name.
    /// </summary>
    /// <param name="todoTaskTagName">The name of the to-do task tag.</param>
    /// <param name="page">The page number to retrieve. Must be greater than zero.</param>
    /// <param name="pageLength">The number of items per page. Must be greater than zero.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a paginated collection of <see cref="TodoTask"/> objects or an error message if the operation fails.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="pageLength"/> is less than or equal to zero.</exception>
    public async Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null)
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
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/by-tag/{todoTaskTagName}?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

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
}
