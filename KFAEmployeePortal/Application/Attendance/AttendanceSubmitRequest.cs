namespace KFAEmployeePortal.Application.Attendance;

public sealed record AttendanceSubmitRequest(
    Guid EmployeeId,
    DateOnly WorkDate,
    string ShiftCode,
    string? ExceptionReason,
    string RequesterUserId,
    string RequesterUserName
);

