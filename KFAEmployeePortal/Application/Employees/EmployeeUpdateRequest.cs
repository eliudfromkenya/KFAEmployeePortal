namespace KFAEmployeePortal.Application.Employees;

public sealed record EmployeeUpdateRequest(
    Guid Id,
    string FullName,
    string? Email,
    string? Phone,
    Guid? OrganizationUnitId,
    string EmploymentType
);

