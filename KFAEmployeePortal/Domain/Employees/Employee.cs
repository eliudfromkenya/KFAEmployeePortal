using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Employees;

public sealed class Employee : BaseEntity
{
    private Employee() : base()
    {
        PayrollNo = string.Empty;
        FullName = string.Empty;
        EmploymentType = EmploymentType.Permanent;
    }

    public Employee(
        Guid id,
        string payrollNo,
        string fullName,
        string? nationalId,
        string? kraPin,
        string? nssfNo,
        string? nhifNo,
        string? email,
        string? phone,
        Guid? organizationUnitId,
        EmploymentType employmentType
    ) : base(id)
    {
        PayrollNo = payrollNo;
        FullName = fullName;
        NationalId = nationalId;
        KraPin = kraPin;
        NssfNo = nssfNo;
        NhifNo = nhifNo;
        Email = email;
        Phone = phone;
        OrganizationUnitId = organizationUnitId;
        EmploymentType = employmentType;
    }

    public string PayrollNo { get; private set; }
    public string FullName { get; private set; }
    public string? NationalId { get; private set; }
    public string? KraPin { get; private set; }
    public string? NssfNo { get; private set; }
    public string? NhifNo { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public Guid? OrganizationUnitId { get; private set; }
    public EmploymentType EmploymentType { get; private set; }

    public void UpdateProfile(string fullName, string? email, string? phone, Guid? organizationUnitId, EmploymentType employmentType)
    {
        FullName = fullName;
        Email = email;
        Phone = phone;
        OrganizationUnitId = organizationUnitId;
        EmploymentType = employmentType;
    }
}
