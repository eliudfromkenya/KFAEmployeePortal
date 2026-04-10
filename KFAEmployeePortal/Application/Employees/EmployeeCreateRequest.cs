namespace KFAEmployeePortal.Application.Employees;

public sealed record EmployeeCreateRequest(
    string PayrollNo,
    string FullName,
    string? NationalId,
    string? KraPin,
    string? NssfNo,
    string? NhifNo,
    string? Email,
    string? Phone,
    Guid? OrganizationUnitId,
    string EmploymentType
);

