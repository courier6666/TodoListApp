using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Views
{
    /// <summary>
    /// Controller responsible for handling errors and returning appropriate views based on the status code.
    /// </summary>
    [Route("Error")]
    public class ErrorController : Controller
    {
        /// <summary>
        /// Handles errors based on the provided status code and returns the corresponding view or redirect.
        /// </summary>
        /// <param name="statusCode">The HTTP status code representing the error type.</param>
        /// <returns>An action result with the appropriate view or redirect.</returns>
        [HttpGet]
        [Route("{statusCode:int}")]
        public IActionResult HandleError(int statusCode)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            return statusCode switch
            {
                401 => this.Redirect("/Account/SignIn"),
                403 => this.Redirect("/Account/SignIn"),
                404 => this.View("NotFound"),
                500 => this.View("ServerError"),
                _ => this.View("GeneralError")
            };
        }
    }
}
