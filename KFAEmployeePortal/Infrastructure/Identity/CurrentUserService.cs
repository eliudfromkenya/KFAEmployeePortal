using KFAEmployeePortal.Application.Common;
using Microsoft.AspNetCore.Http;

namespace KFAEmployeePortal.Infrastructure.Identity;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        this.accessor = accessor;
    }

    public string? GetUserId()
    {
        return accessor.HttpContext?.User?.FindFirst("sub")?.Value
            ?? accessor.HttpContext?.User?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
    }

    public string? GetUserName()
    {
        return accessor.HttpContext?.User?.Identity?.Name;
    }

    public bool IsAuthenticated()
    {
        return accessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
    }
}

