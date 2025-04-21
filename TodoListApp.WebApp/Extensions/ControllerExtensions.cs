using System;
using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Extensions;

public static class ControllerExtensions
{
    public static IEnumerable<string> GetModelStateErrors(this Controller controller)
    {
        ArgumentNullException.ThrowIfNull(controller);

        return controller.ModelState
            .Where(ms => ms.Value!.Errors.Any())
            .SelectMany(ms => ms.Value!.Errors.Select(e => e.ErrorMessage));
    }

    public static string GetReturnUrlFromUri(this Uri? uri)
    {
        return uri?.ToString() ?? "/";
    }
}
