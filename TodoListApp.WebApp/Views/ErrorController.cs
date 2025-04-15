using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Views;
public class ErrorController : Controller
{
    [Route("Error/{statusCode:int}")]
    public IActionResult HandleError(int statusCode)
    {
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
