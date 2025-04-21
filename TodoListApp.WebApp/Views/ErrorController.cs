using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Views;

[Route("Error")]
public class ErrorController : Controller
{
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
