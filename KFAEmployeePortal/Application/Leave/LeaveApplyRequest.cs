namespace KFAEmployeePortal.Application.Leave;

public sealed record LeaveApplyRequest(
    Guid EmployeeId,
    string RequesterUserId,
    string RequesterUserName,
    Guid LeaveTypeId,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Notes
);

