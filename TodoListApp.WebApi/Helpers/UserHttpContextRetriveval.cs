using TodoListApp.WebApi.Services.Interfaces;
using System.Security.Claims;

namespace TodoListApp.WebApi.Helpers;

public class UserHttpContextRetriveval : IUserContextRetrievalHelper
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public UserHttpContextRetriveval(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public long Id
    {
        get
        {
            string? id = this.httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool result = long.TryParse(id, out long resultId);

            if (!result)
            {
                return 0;
            }

            return resultId;
        }
    }

    public bool IsAuthenticated { get => this.httpContextAccessor?.HttpContext?.User?.Identity?.IsAuthenticated ?? false; }
}
