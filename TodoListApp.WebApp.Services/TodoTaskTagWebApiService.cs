using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.Services;
public class TodoTaskTagWebApiService : ITodoTaskTagWebApiService
{
    private const string BaseResourceUrl = "todotasktags";

    private const string TasksApiBaseResourceUrl = "todotasks";

    private readonly HttpClient httpClient;

    public TodoTaskTagWebApiService(IHttpClientFactory clientFactory)
    {
        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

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

        return Result.Failure((int)response.StatusCode, response.ToString());
    }

    public async Task<Result> AddExistingTagToTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        using StringContent jsonContent =
            new StringContent(string.Empty);

        using HttpResponseMessage response = await this.httpClient.PostAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/{BaseResourceUrl}/{todoTaskTagId}"), jsonContent, token ?? CancellationToken.None);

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

        using HttpResponseMessage response = await this.httpClient.PostAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/{BaseResourceUrl}"), jsonContent, token ?? CancellationToken.None);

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

    public async Task<Result<IEnumerable<TodoTaskTag>>> GetAssignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{taskId}/{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskTag>>((int)response.StatusCode, response.ToString());
        }

        var todoTaskTags = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskTagWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (todoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return ResultFactory.Success(
            todoTaskTags.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result<IEnumerable<TodoTaskTag>>> GetAsync(CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskTag>>((int)response.StatusCode, response.ToString());
        }

        var todoTaskTags = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskTagWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (todoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return ResultFactory.Success(
            todoTaskTags.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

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

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<PagingInfo<TodoTaskTag>>((int)response.StatusCode, response.ToString());
        }

        var pagedTodoTaskTags = await response.Content.
            ReadFromJsonAsync<PagingInfo<TodoTaskTagWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (pagedTodoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return ResultFactory.Success(
            pagedTodoTaskTags.MapTo(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result<TodoTaskTag>> GetByIdAsync(long id, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<TodoTaskTag>((int)response.StatusCode, response.ToString());
        }

        var todoTaskTagWebApiModel = await response.Content.ReadFromJsonAsync<TodoTaskTagWebApiModel>(cancellationToken: token ?? CancellationToken.None);

        if (todoTaskTagWebApiModel is null)
        {
            throw new InvalidOperationException("Failed to deserialize a todo task tag!");
        }

        return ResultFactory.Success(todoTaskTagWebApiModel.MapToTodoTaskTag(), (int)response.StatusCode);
    }

    public async Task<Result<TodoTaskTag>> GetByTagNameAsync(string tagName, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/byname/{tagName}"), token ?? CancellationToken.None);

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<TodoTaskTag>((int)response.StatusCode, response.ToString());
        }

        var todoTaskTagWebApiModel = await response.Content.ReadFromJsonAsync<TodoTaskTagWebApiModel>(cancellationToken: token ?? CancellationToken.None);

        if (todoTaskTagWebApiModel is null)
        {
            throw new InvalidOperationException("Failed to deserialize a todo task tag!");
        }

        return ResultFactory.Success(todoTaskTagWebApiModel.MapToTodoTaskTag(), (int)response.StatusCode);
    }

    public async Task<Result<IEnumerable<TodoTaskTag>>> GetUnassignedTagsForTaskAsync(long taskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{taskId}/{BaseResourceUrl}/unassigned"), token ?? CancellationToken.None);

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTaskTag>>((int)response.StatusCode, response.ToString());
        }

        var todoTaskTags = await response.Content.
            ReadFromJsonAsync<IEnumerable<TodoTaskTagWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (todoTaskTags is null)
        {
            throw new InvalidOperationException("Failed to deserialize a collection of todo task tags");
        }

        return ResultFactory.Success(
            todoTaskTags.Select(t => t.MapToTodoTaskTag()),
            (int)response.StatusCode);
    }

    public async Task<Result> RemoveTagFromTodoTaskAsync(long todoTaskTagId, long todoTaskId, CancellationToken? token = null)
    {
        using HttpResponseMessage response = await this.httpClient.DeleteAsync(new Uri($"{this.httpClient.BaseAddress}{TasksApiBaseResourceUrl}/{todoTaskId}/{BaseResourceUrl}/{todoTaskTagId}"), token ?? CancellationToken.None);

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        return Result.Failure((int)response.StatusCode, response.ToString());
    }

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

        return Result.Failure((int)response.StatusCode, response.ToString());
    }
}
