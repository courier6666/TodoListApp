using System.Net.Http.Json;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;
using TodoListApp.WebApp.Models.Factories;

namespace TodoListApp.WebApp.Services.Extensions
{
    /// <summary>
    /// Provides extension methods for handling HTTP response messages, specifically for processing bad request responses.
    /// </summary>
    public static class HttpResponseExtensions
    {
        /// <summary>
        /// Processes a bad request response and returns a result with the error details.
        /// </summary>
        /// <typeparam name="T">The type of the result value.</typeparam>
        /// <param name="response">The HTTP response message.</param>
        /// <param name="token">The cancellation token to cancel the operation, if required.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the error details.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the response is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the bad request response fails to deserialize.</exception>
        public static async Task<Result<T>> ProccessBadRequestAsync<T>(this HttpResponseMessage response, CancellationToken? token = null)
        {
            ValidateResponse(response);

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

        /// <summary>
        /// Processes a bad request response and returns a result with the error details.
        /// </summary>
        /// <param name="response">The HTTP response message.</param>
        /// <param name="token">The cancellation token to cancel the operation, if required.</param>
        /// <returns>A task that represents the asynchronous operation, containing the result with the error details.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the response is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the bad request response fails to deserialize.</exception>
        public static async Task<Result> ProccessBadRequestAsync(this HttpResponseMessage response, CancellationToken? token = null)
        {
            ValidateResponse(response);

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

        private static void ValidateResponse(HttpResponseMessage response)
        {
            ArgumentNullException.ThrowIfNull(response);
        }
    }
}
