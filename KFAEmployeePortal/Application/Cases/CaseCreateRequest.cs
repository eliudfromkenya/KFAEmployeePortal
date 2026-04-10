namespace KFAEmployeePortal.Application.Cases;

public sealed record CaseCreateRequest(
    Guid EmployeeId,
    string CaseType,
    string Summary,
    string ConfidentialityLevel,
    string OpenedByUserId,
    string OpenedByUserName
);

