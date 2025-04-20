using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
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
public class TodoTaskSearchByTagWebApiService : ITodoTaskSearchByTagWebApiService
{
    private const string BaseResourceUrl = "todotasks";

    private readonly HttpClient httpClient;

    public TodoTaskSearchByTagWebApiService(IHttpClientFactory clientFactory)
    {
        this.httpClient = clientFactory.CreateClient("TodoListAppWebApi");
    }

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
