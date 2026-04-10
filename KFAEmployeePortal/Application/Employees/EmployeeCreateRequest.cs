namespace KFAEmployeePortal.Application.Employees;

public sealed record EmployeeCreateRequest(
    string PayrollNo,
    string FullName,
    string? NationalId,
    string? KRApin,
    string? NSSFNo,
    string? NHIFNo,
    string? Email,
    string? Phone,
    Guid? OrganizationUnitId,
    string EmploymentType
);

