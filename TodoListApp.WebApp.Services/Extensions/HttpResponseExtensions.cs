using System.Net.Http.Json;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;

namespace TodoListApp.WebApp.Services.Extensions;
public static class HttpResponseExtensions
{
    public static async Task<Result<T>> ProccessBadRequestAsync<T>(this HttpResponseMessage response, CancellationToken? token = null)
    {
        ArgumentNullException.ThrowIfNull(response);

        var badRequestResponse = await response.Content.ReadFromJsonAsync<BadRequestModel>(cancellationToken: token ?? CancellationToken.None);

        if (badRequestResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize bad request response!");
        }

        List<string> errorsContent = new List<string>
        {
            badRequestResponse.Title,
        };

        errorsContent.AddRange(badRequestResponse.Errors.SelectMany(e => e.Value));

        return ResultFactory.Failure<T>((int)response.StatusCode, string.Join("\n", errorsContent));
    }

    public static async Task<Result> ProccessBadRequestAsync(this HttpResponseMessage response, CancellationToken? token = null)
    {
        ArgumentNullException.ThrowIfNull(response);

        var badRequestResponse = await response.Content.ReadFromJsonAsync<BadRequestModel>(cancellationToken: token ?? CancellationToken.None);

        if (badRequestResponse is null)
        {
            throw new InvalidOperationException("Failed to deserialize bad request response!");
        }

        List<string> errorsContent = new List<string>
         {
             badRequestResponse.Title,
         };

        errorsContent.AddRange(badRequestResponse.Errors.SelectMany(e => e.Value));

        return Result.Failure((int)response.StatusCode, string.Join("\n", errorsContent));
    }
}
