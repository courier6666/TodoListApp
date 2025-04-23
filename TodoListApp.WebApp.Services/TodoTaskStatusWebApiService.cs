using System.Net.Http.Json;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;
using TodoListApp.WebApp.Services.Extensions;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Provides methods for interacting with the TodoTaskStatus API endpoints.
/// </summary>
public class TodoTaskStatusWebApiService : ITodoTaskStatusWebApiService
{
    private const string BaseResourceUrl = "todotaskstatuses";

    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskStatusWebApiService"/> class with the specified HTTP client factory.
    /// </summary>
    /// <param name="clientFactory">The factory used to create the HTTP client.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="clientFactory"/> is null.</exception>
    public TodoTaskStatusWebApiService(IHttpClientFactory clientFactory)
    {
        ArgumentNullException.ThrowIfNull(clientFactory);

        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

    /// <summary>
    /// Retrieves all available to-do task statuses from the API.
    /// </summary>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a collection of <see cref="TodoTaskStatus"/> objects or an error message if the operation fails.</returns>
    public async Task<Result<IEnumerable<TodoTaskStatus>>> GetAllStatusesAsync(CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTaskStatus>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskStatusWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskStatus>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => new TodoTaskStatus()
            {
                Id = t.Id ?? 0,
                Status = t.Status,
            }),
            (int)response.StatusCode);
    }
}
