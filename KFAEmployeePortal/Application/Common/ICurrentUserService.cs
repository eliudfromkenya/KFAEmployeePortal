namespace KFAEmployeePortal.Application.Common;

public interface ICurrentUserService
{
    string? GetUserId();
    string? GetUserName();
    bool IsAuthenticated();
}

