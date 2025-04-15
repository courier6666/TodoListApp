using System.Net.Http.Json;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Services;
public class TodoTaskStatusWebApiService : ITodoTaskStatusWebApiService
{
    private const string BaseResourceUrl = "todotaskstatuses";

    private readonly HttpClient httpClient;

    public TodoTaskStatusWebApiService(IHttpClientFactory clientFactory)
    {
        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

    public async Task<Result<IEnumerable<TodoTaskStatus>>> GetAllStatusesAsync(CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskStatus>>((int)response.StatusCode, response.ToString());
        }

        var todoTaskStatusWebApiModels = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskStatusWebApiModel>>();

        if (todoTaskStatusWebApiModels is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task statuses.");
        }

        return ResultFactory.Success(
            todoTaskStatusWebApiModels.Select(t => new TodoTaskStatus()
            {
                Id = t.Id ?? 0,
                Status = t.Status,
            }),
            (int)response.StatusCode);
    }
}
