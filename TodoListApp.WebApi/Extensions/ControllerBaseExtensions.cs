using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApi.Extensions;

public static class ControllerBaseExtensions
{
    public static object CreateValidationErrorResponse(this ControllerBase controllerBase)
    {
        ArgumentNullException.ThrowIfNull(controllerBase);

        return new
        {
            Title = "Validation Failed",
            Status = StatusCodes.Status400BadRequest,
            Errors = controllerBase.ModelState
                .Where(ms => ms.Value!.Errors.Any())
                .ToDictionary(
                    ms => ms.Key,
                    ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()),
        };
    }

    public static IEnumerable<string> GetModelStateErrors(this ControllerBase controllerBase)
    {
        ArgumentNullException.ThrowIfNull(controllerBase);

        return controllerBase.ModelState
            .Where(ms => ms.Value!.Errors.Any())
            .SelectMany(ms => ms.Value!.Errors.Select(e => e.ErrorMessage));
    }
}
