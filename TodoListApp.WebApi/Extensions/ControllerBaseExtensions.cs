using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApi.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="ControllerBase"/> to handle model validation errors.
    /// </summary>
    public static class ControllerBaseExtensions
    {
        /// <summary>
        /// Creates a standardized validation error response containing the model state errors.
        /// </summary>
        /// <param name="controllerBase">The <see cref="ControllerBase"/> instance.</param>
        /// <returns>An anonymous object containing the validation error response.</returns>
        public static object CreateValidationErrorResponse(this ControllerBase controllerBase)
        {
            ValidateControllerBase(controllerBase);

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

        /// <summary>
        /// Retrieves all model state errors as a collection of error messages.
        /// </summary>
        /// <param name="controllerBase">The <see cref="ControllerBase"/> instance.</param>
        /// <returns>A collection of error messages from the model state.</returns>
        public static IEnumerable<string> GetModelStateErrors(this ControllerBase controllerBase)
        {
            ValidateControllerBase(controllerBase);

            return controllerBase.ModelState
                .Where(ms => ms.Value!.Errors.Any())
                .SelectMany(ms => ms.Value!.Errors.Select(e => e.ErrorMessage));
        }

        private static void ValidateControllerBase(ControllerBase? controllerBase)
        {
            ArgumentNullException.ThrowIfNull(controllerBase);
        }
    }
}
