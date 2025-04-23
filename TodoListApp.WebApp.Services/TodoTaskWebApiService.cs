using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TodoListApp.SharedFeatures;
using TodoListApp.SharedFeatures.Enums;
using TodoListApp.SharedFeatures.Models;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.SharedFeatures.QueryFilters;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;
using TodoListApp.WebApp.Services.Extensions;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Service for interacting with the TodoTask Web API. This service provides methods for CRUD operations on TodoTasks.
/// </summary>
public class TodoTaskWebApiService : ITodoTaskWebApiService
{
    private const string BaseResourceUrl = "todotasks";

    private const string TodoListResourceUrl = "todolists";

    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskWebApiService"/> class.
    /// </summary>
    /// <param name="httpClientFactory">The factory to create instances of <see cref="HttpClient"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown if the <paramref name="httpClientFactory"/> is null.</exception>
    public TodoTaskWebApiService(IHttpClientFactory httpClientFactory)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);

        this.httpClient = httpClientFactory.CreateClient("TodoListAppWebApi");
    }

    /// <summary>
    /// Asynchronously adds a new TodoTask to the system by sending a POST request to the TodoTask API.
    /// </summary>
    /// <param name="model">The TodoTask model to be added.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> AddAsync(TodoTask model, CancellationToken? token = null)
    {
        var apiModel = model.MapToTodoTaskWebApiModel();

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
    /// Asynchronously changes the status of a specific assigned TodoTask by sending a PATCH request to the TodoTask API.
    /// </summary>
    /// <param name="taskId">The ID of the task whose status is to be changed.</param>
    /// <param name="statusId">The ID of the status to assign to the task.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> ChangeAssignedTaskStatusWithStatusIdAsync(long taskId, long statusId, CancellationToken? token = null)
    {
        using StringContent content = new StringContent(string.Empty);

        using HttpResponseMessage response =
            await this.httpClient.PatchAsync(
                new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/assigned/{taskId}/status/{statusId}"),
                content,
                token ?? CancellationToken.None);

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
            return Result.Failure((int)response.StatusCode, "You are not authorized to change status of todo task!");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
    }

    /// <summary>
    /// Asynchronously changes the status of a specific assigned TodoTask by sending a PATCH request to the TodoTask API with a status name.
    /// </summary>
    /// <param name="taskId">The ID of the task whose status is to be changed.</param>
    /// <param name="statusName">The name of the status to assign to the task.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> ChangeAssignedTaskStatusWithStatusNameAsync(long taskId, string statusName, CancellationToken? token = null)
    {
        using StringContent jsonContent =
            new StringContent(
                JsonSerializer.Serialize(new TodoTaskStatusWebApiModel() { Status = statusName }),
                Encoding.UTF8,
                "application/json");

        using HttpResponseMessage response =
            await this.httpClient.PatchAsync(
                new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/assigned/{taskId}/status"),
                jsonContent,
                token ?? CancellationToken.None);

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
            return Result.Failure((int)response.StatusCode, "You are not authorized to change status of todo task!");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
    }

    /// <summary>
    /// Asynchronously changes the status of a specific TodoTask by sending a PATCH request to the TodoTask API with a status ID.
    /// </summary>
    /// <param name="taskId">The ID of the task whose status is to be changed.</param>
    /// <param name="statusId">The ID of the status to assign to the task.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> ChangeTaskStatusWithStatusIdAsync(long taskId, long statusId, CancellationToken? token = null)
    {
        using StringContent jsonContent =
            new StringContent(string.Empty);

        using HttpResponseMessage response =
            await this.httpClient.PatchAsync(
                new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{taskId}/status/{statusId}"),
                jsonContent,
                token ?? CancellationToken.None);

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
            return Result.Failure((int)response.StatusCode, "You are not authorized to change status of todo task!");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
    }

    /// <summary>
    /// Asynchronously changes the status of a specific TodoTask by sending a PATCH request to the TodoTask API with a status name.
    /// </summary>
    /// <param name="taskId">The ID of the task whose status is to be changed.</param>
    /// <param name="statusName">The name of the status to assign to the task.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> ChangeTaskStatusWithStatusNameAsync(long taskId, string statusName, CancellationToken? token = null)
    {
        using StringContent jsonContent =
        new StringContent(
            JsonSerializer.Serialize(new TodoTaskStatusWebApiModel() { Status = statusName }),
            Encoding.UTF8,
            "application/json");

        using HttpResponseMessage response =
            await this.httpClient.PatchAsync(
                new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{taskId}/status"),
                jsonContent,
                token ?? CancellationToken.None);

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
            return Result.Failure((int)response.StatusCode, "You are not authorized to change status of todo task!");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
    }

    /// <summary>
    /// Asynchronously deletes a TodoTask by sending a DELETE request to the TodoTask API.
    /// </summary>
    /// <param name="id">The ID of the task to be deleted.</param>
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

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync(token);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return Result.Failure((int)response.StatusCode, "You are not authorized to delete this todo task!");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
    }

    /// <summary>
    /// Asynchronously retrieves a filtered list of assigned TodoTasks for a specific assignee.
    /// </summary>
    /// <param name="assigneedId">The ID of the assignee whose tasks are being fetched.</param>
    /// <param name="todoTaskFilter">An optional filter to apply to the list of tasks.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a list of filtered TodoTasks or an error message.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTask>>> GetAllFilteredAssignedTasksAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/assigned/{assigneedId}?{GetQueryStringFromTodoTaskFilter(todoTaskFilter, false)}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTask>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTask>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTask()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a paginated list of filtered assigned TodoTasks for a specific assignee.
    /// </summary>
    /// <param name="assigneedId">The ID of the assignee whose tasks are being fetched.</param>
    /// <param name="todoTaskFilter">An optional filter to apply to the list of tasks.</param>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of tasks to retrieve per page.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a paginated list of filtered TodoTasks or an error message.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
    public async Task<Result<PagingInfo<TodoTask>>> GetAllFilteredAssignedTasksPaginatedAsync(long assigneedId, TodoTaskFilter? todoTaskFilter, int page, int pageLength, CancellationToken? token = null)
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
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/assigned/{assigneedId}?{GetQueryStringFromTodoTaskFilter(todoTaskFilter, false)}&page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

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
    /// Asynchronously retrieves all TodoTasks from the API.
    /// </summary>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a list of TodoTasks or an error message.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTask>>> GetAsync(CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTask>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTask>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTask()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a paginated list of TodoTasks from the API.
    /// </summary>
    /// <param name="page">The page number for pagination.</param>
    /// <param name="pageLength">The number of tasks to retrieve per page.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a paginated list of TodoTasks or an error message.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<PagingInfo<TodoTask>>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null)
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
    /// Asynchronously retrieves a TodoTask by its ID from the API.
    /// </summary>
    /// <param name="id">The ID of the TodoTask to retrieve.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the TodoTask or an error message.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<TodoTask>> GetByIdAsync(long id, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<TodoTask>(token);
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoTaskWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize API response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<TodoTask>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
        }

        return ResultFactory.Success(
            apiResponse.Data!.MapToTodoTask(),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a TodoTask by its ID along with its associated TodoList from the API.
    /// </summary>
    /// <param name="id">The ID of the TodoTask to retrieve.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing the TodoTask with its TodoList or an error message.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<TodoTask>> GetByIdWithListAsync(long id, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{id}/with-todolist"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<TodoTask>(token);
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TodoTaskWebApiModel>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize API response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<TodoTask>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error occurred.");
        }

        return ResultFactory.Success(
            apiResponse.Data!.MapToTodoTaskWithList(),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously updates an existing TodoTask.
    /// </summary>
    /// <param name="model">The TodoTask model to update.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result indicating the success or failure of the update operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result> UpdateAsync(TodoTask model, CancellationToken? token = null)
    {
        var apiModel = model.MapToTodoTaskWebApiModel();

        using StringContent jsonContent =
            new StringContent(
                JsonSerializer.Serialize(apiModel),
                Encoding.UTF8,
                "application/json");

        using HttpResponseMessage response = await this.httpClient.PutAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}/{apiModel.Id}"), jsonContent, token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync(token);
        }

        if (response.IsSuccessStatusCode)
        {
            return Result.Success((int)response.StatusCode);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return Result.Failure((int)response.StatusCode, "You are not authorized to update this todo task!");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        return Result.Failure((int)response.StatusCode, apiResponse.ErrorMessage ?? string.Empty);
    }

    /// <summary>
    /// Asynchronously retrieves a paginated list of TodoTasks filtered by title.
    /// </summary>
    /// <param name="title">The title to filter TodoTasks by.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a paginated list of TodoTasks or an error message.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTitlePaginatedAsync(string title, int page, int pageLength, CancellationToken? token = null)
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
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}?page={page}&pageLength={pageLength}{(!string.IsNullOrWhiteSpace(title) ? "&title=" + title : string.Empty)}"), token ?? CancellationToken.None);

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
    /// Asynchronously retrieves a list of TodoTasks filtered by title.
    /// </summary>
    /// <param name="title">The title to filter TodoTasks by.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a collection of TodoTasks or an error message.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTitleAsync(string title, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{BaseResourceUrl}{(string.IsNullOrWhiteSpace(title) ? "?title=" + title : string.Empty)}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTask>>(token);
        }

        var apiResponse = await response.Content.
            ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTask>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTask()),
            (int)response.StatusCode);
    }

    /// <summary>
    /// Asynchronously retrieves a paginated list of TodoTasks associated with a specific TodoList, filtered by TodoList ID.
    /// </summary>
    /// <param name="todoListId">The ID of the TodoList to retrieve TodoTasks for.</param>
    /// <param name="page">The page number to retrieve.</param>
    /// <param name="pageLength">The number of items per page.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a paginated list of TodoTasks or an error message.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the page or pageLength is less than or equal to zero.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksOfTodoListByIdPaginatedAsync(long todoListId, int page, int pageLength, CancellationToken? token = null)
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
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TodoListResourceUrl}/{todoListId}/{BaseResourceUrl}?page={page}&pageLength={pageLength}"), token ?? CancellationToken.None);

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
    /// Asynchronously retrieves a list of TodoTasks associated with a specific TodoList, filtered by TodoList ID.
    /// </summary>
    /// <param name="todoListId">The ID of the TodoList to retrieve TodoTasks for.</param>
    /// <param name="token">An optional cancellation token to cancel the operation.</param>
    /// <returns>A result containing a collection of TodoTasks or an error message.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the API response cannot be deserialized.</exception>
    public async Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksOfTodoListByIdAsync(long todoListId, CancellationToken? token = null)
    {
        using HttpResponseMessage response =
            await this.httpClient.GetAsync(new Uri($"{this.httpClient.BaseAddress}{TodoListResourceUrl}/{todoListId}/{BaseResourceUrl}"), token ?? CancellationToken.None);

        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return await response.ProccessBadRequestAsync<IEnumerable<TodoTask>>(token);
        }

        var apiResponse = await response.Content.
             ReadFromJsonAsync<ApiResponse<IEnumerable<TodoTaskWebApiModel>>>(cancellationToken: token ?? CancellationToken.None);

        if (apiResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize api response!");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ResultFactory.Failure<IEnumerable<TodoTask>>((int)response.StatusCode, apiResponse.ErrorMessage ?? "An error has occured!");
        }

        return ResultFactory.Success(
            apiResponse.Data!.Select(t => t.MapToTodoTask()),
            (int)response.StatusCode);
    }

    private static string GetQueryStringFromTodoTaskFilter(TodoTaskFilter? todoTaskFilter, bool includePrefix = true)
    {
        if (todoTaskFilter == null)
        {
            return string.Empty;
        }

        List<string> queryParams = new List<string>();

        if (todoTaskFilter.MaxDueDate != null)
        {
            queryParams.Add($"{nameof(TodoTaskFilter.MaxDueDate)}={todoTaskFilter.MaxDueDate.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture)}");
        }

        if (todoTaskFilter.MinDueDate != null)
        {
            queryParams.Add($"{nameof(TodoTaskFilter.MinDueDate)}={todoTaskFilter.MinDueDate.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture)}");
        }

        if (todoTaskFilter.MaxCreateDate != null)
        {
            queryParams.Add($"{nameof(TodoTaskFilter.MaxCreateDate)}={todoTaskFilter.MaxCreateDate.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture)}");
        }

        if (todoTaskFilter.MinCreateDate != null)
        {
            queryParams.Add($"{nameof(TodoTaskFilter.MinCreateDate)}={todoTaskFilter.MinCreateDate.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture)}");
        }

        if (todoTaskFilter.Status != null)
        {
            queryParams.Add($"{nameof(TodoTaskFilter.Status)}={todoTaskFilter.Status}");
        }

        if (todoTaskFilter.SortDirection != null)
        {
            string enumString = Enum.GetName(typeof(SortDirection), todoTaskFilter.SortDirection) ?? string.Empty;
            queryParams.Add($"{nameof(TodoTaskFilter.SortDirection)}={enumString}");
        }

        if (todoTaskFilter.OrderBy != null)
        {
            string enumString = Enum.GetName(typeof(TodoTaskFilterOrderBy), todoTaskFilter.OrderBy) ?? string.Empty;
            queryParams.Add($"{nameof(TodoTaskFilter.OrderBy)}={enumString}");
        }

        if (queryParams.Count == 0)
        {
            return string.Empty;
        }

        return (includePrefix ? "?" : string.Empty) + string.Join("&", queryParams).Replace(" ", "%20", StringComparison.CurrentCulture);
    }
}
