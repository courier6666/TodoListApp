using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;

namespace TodoListApp.WebApp.Services.Extensions;
public static class HttpResponseExtensions
{
    public static async Task<Result<T>> ProccessBadRequestAsync<T>(this HttpResponseMessage response, CancellationToken? token = null)
    {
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
