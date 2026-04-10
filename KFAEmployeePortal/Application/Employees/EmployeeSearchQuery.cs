namespace KFAEmployeePortal.Application.Employees;

public sealed record EmployeeSearchQuery(
    string? Search,
    Guid? OrganizationUnitId,
    string? EmploymentType
);

