using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Extensions;

/// <summary>
/// Provides extension methods for working with <see cref="Controller"/> objects in the TodoList application.
/// </summary>
public static class ControllerExtensions
{
    /// <summary>
    /// Retrieves all error messages from the model state of the given <see cref="Controller"/>.
    /// </summary>
    /// <param name="controller">The <see cref="Controller"/> object from which to retrieve the model state errors.</param>
    /// <returns>A collection of error messages from the model state.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="controller"/> is <c>null</c>.</exception>
    public static IEnumerable<string> GetModelStateErrors(this Controller controller)
    {
        ValidateNotNull(controller);

        return controller.ModelState
            .Where(ms => ms.Value!.Errors.Any())
            .SelectMany(ms => ms.Value!.Errors.Select(e => e.ErrorMessage));
    }

    /// <summary>
    /// Retrieves the return URL from the given <see cref="Uri"/> object, or a default value if the <paramref name="uri"/> is <c>null</c>.
    /// </summary>
    /// <param name="uri">The <see cref="Uri"/> object from which to retrieve the return URL.</param>
    /// <returns>The return URL as a string, or "/" if the <paramref name="uri"/> is <c>null</c>.</returns>
    public static string GetReturnUrlFromUri(this Uri? uri)
    {
        return uri?.ToString() ?? "/";
    }

    private static void ValidateNotNull<T>(T? value)
    {
        ArgumentNullException.ThrowIfNull(value);
    }
}
