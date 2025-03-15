using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Views;
public class ErrorController : Controller
{
    [Route("Error/{statusCode}")]
    public IActionResult HandleError(int statusCode)
    {
        return statusCode switch
        {
            404 => this.View("NotFound"),
            500 => this.View("ServerError"),
            _ => this.View("GeneralError")
        };
    }
}
