using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.Services;
public class TodoTaskTagWebApiService : ITodoTaskTagWebApiService
{
    private const string BaseUrl = "todotasktags";

    private const string TasksApiBaseUrl = "todotasks";

    private readonly HttpClient httpClient;

    public TodoTaskTagWebApiService(IHttpClientFactory clientFactory)
    {
        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

    public async Task<Result> AddAsync(TodoTaskTag model)
    {
        var apiModel = model.MapToTodoTaskTagWebApiModel();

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

    public async Task<Result> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        using StringContent jsonContent =
            new StringContent(string.Empty);

        using HttpResponseMessage response = await this.httpClient.PostAsync($"{TasksApiBaseUrl}/{todoTaskId}/{BaseUrl}/{todoTaskTagId}", jsonContent);

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        return Result.Failure((int)response.StatusCode, response.ToString());
    }

    public async Task<Result> AddNewTagToTodoTaskAsync(TodoTaskTag todoTaskTag, long todoTaskId, CancellationToken? token = null)
    {
        var apiModel = todoTaskTag.MapToTodoTaskTagWebApiModel();

        using StringContent jsonContent =
            new StringContent(
                JsonSerializer.Serialize(apiModel),
                Encoding.UTF8,
                "application/json");

        using HttpResponseMessage response = await this.httpClient.PostAsync($"{TasksApiBaseUrl}/{todoTaskId}/{BaseUrl}", jsonContent);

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

    public async Task<Result<IEnumerable<TodoTaskTag>>> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync($"{TasksApiBaseUrl}/{taskId}/{BaseUrl}");

        if (!response.IsSuccessStatusCode)
        {
            return Result<IEnumerable<TodoTaskTag>>.Failure((int)response.StatusCode, response.ToString());
        }

        var todoTaskTags = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskTagWebApiModel>>();

        if (todoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return Result<IEnumerable<TodoTaskTag>>.Success(
            todoTaskTags.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result<IEnumerable<TodoTaskTag>>> GetAsync()
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync($"{BaseUrl}");

        if (!response.IsSuccessStatusCode)
        {
            return Result<IEnumerable<TodoTaskTag>>.Failure((int)response.StatusCode, response.ToString());
        }

        var todoTaskTags = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskTagWebApiModel>>();

        if (todoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return Result<IEnumerable<TodoTaskTag>>.Success(
            todoTaskTags.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result<PagingInfo<TodoTaskTag>>> GetAtPageAsync(int page, int pageLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageLength);

        using HttpResponseMessage response =
            await this.httpClient.GetAsync($"{BaseUrl}?page={page}&pageLength={pageLength}");

        if (!response.IsSuccessStatusCode)
        {
            return Result<PagingInfo<TodoTaskTag>>.Failure((int)response.StatusCode, response.ToString());
        }

        var pagedTodoTaskTags = await response.Content.
            ReadFromJsonAsync<PagingInfo<TodoTaskTagWebApiModel>>();

        if (pagedTodoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return Result<PagingInfo<TodoTaskTag>>.Success(
            pagedTodoTaskTags.MapTo(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result<TodoTaskTag>> GetByIdAsync(long id)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync($"{BaseUrl}/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return Result<TodoTaskTag>.Failure((int)response.StatusCode, response.ToString());
        }

        var todoTaskTagWebApiModel = await response.Content.ReadFromJsonAsync<TodoTaskTagWebApiModel>();

        if (todoTaskTagWebApiModel is null)
        {
            throw new InvalidOperationException("Failed to deserialize a todo task tag!");
        }

        return Result<TodoTaskTag>.Success(todoTaskTagWebApiModel.MapToTodoTaskTag(), (int)response.StatusCode);
    }

    public async Task<Result<TodoTaskTag>> GetByTagNameAsync(string tagName, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync($"{BaseUrl}/byname/{tagName}");

        if (!response.IsSuccessStatusCode)
        {
            return Result<TodoTaskTag>.Failure((int)response.StatusCode, response.ToString());
        }

        var todoTaskTagWebApiModel = await response.Content.ReadFromJsonAsync<TodoTaskTagWebApiModel>();

        if (todoTaskTagWebApiModel is null)
        {
            throw new InvalidOperationException("Failed to deserialize a todo task tag!");
        }

        return Result<TodoTaskTag>.Success(todoTaskTagWebApiModel.MapToTodoTaskTag(), (int)response.StatusCode);
    }

    public async Task<Result<IEnumerable<TodoTaskTag>>> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync($"{TasksApiBaseUrl}/{taskId}/{BaseUrl}/unassigned");

        if (!response.IsSuccessStatusCode)
        {
            return Result<IEnumerable<TodoTaskTag>>.Failure((int)response.StatusCode, response.ToString());
        }

        var todoTaskTags = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskTagWebApiModel>>();

        if (todoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return Result<IEnumerable<TodoTaskTag>>.Success(
            todoTaskTags.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response = await this.httpClient.DeleteAsync($"{TasksApiBaseUrl}/{todoTaskId}/{BaseUrl}/{todoTaskTagId}");

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        return Result.Failure((int)response.StatusCode, response.ToString());
    }

    public async Task<Result> UpdateAsync(TodoTaskTag model)
    {
        var apiModel = model.MapToTodoTaskTagWebApiModel();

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
