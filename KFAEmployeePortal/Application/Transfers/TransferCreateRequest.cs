namespace KFAEmployeePortal.Application.Transfers;

public sealed record TransferCreateRequest(
    Guid EmployeeId,
    Guid? FromOrganizationUnitId,
    Guid? ToOrganizationUnitId,
    DateOnly EffectiveDate,
    string? Notes,
    string RequesterUserId,
    string RequesterUserName
);

