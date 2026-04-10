namespace KFAEmployeePortal.Application.Contracts;

public sealed record ContractCreateRequest(
    Guid EmployeeId,
    string Title,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Notes
);

