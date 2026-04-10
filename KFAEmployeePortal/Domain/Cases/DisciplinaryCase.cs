using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Cases;

public sealed class DisciplinaryCase : BaseEntity
{
    private DisciplinaryCase() : base()
    {
        CaseType = string.Empty;
        Summary = string.Empty;
        ConfidentialityLevel = "Internal";
        Status = CaseStatus.Open;
        OpenedByUserId = string.Empty;
        OpenedByUserName = string.Empty;
    }

    public DisciplinaryCase(Guid id, Guid employeeId, string caseType, string summary, string confidentialityLevel, string openedByUserId, string openedByUserName) : base(id)
    {
        EmployeeId = employeeId;
        CaseType = caseType;
        Summary = summary;
        ConfidentialityLevel = confidentialityLevel;
        OpenedByUserId = openedByUserId;
        OpenedByUserName = openedByUserName;
        Status = CaseStatus.Open;
    }

    public Guid EmployeeId { get; private set; }
    public string CaseType { get; private set; }
    public string Summary { get; private set; }
    public string ConfidentialityLevel { get; private set; }
    public CaseStatus Status { get; private set; }
    public string OpenedByUserId { get; private set; }
    public string OpenedByUserName { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }

    public void Close()
    {
        Status = CaseStatus.Closed;
        ClosedAtUtc = DateTime.UtcNow;
    }
}

