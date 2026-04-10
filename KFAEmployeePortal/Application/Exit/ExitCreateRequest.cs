namespace KFAEmployeePortal.Application.Exit;

public sealed record ExitCreateRequest(
    Guid EmployeeId,
    DateOnly LastWorkingDate,
    string Reason,
    string RequesterUserId,
    string RequesterUserName
);

