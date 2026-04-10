using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Contracts;

public sealed class EmploymentContract : BaseEntity
{
    private EmploymentContract() : base()
    {
        Title = string.Empty;
        Status = ContractStatus.Active;
    }

    public EmploymentContract(Guid id, Guid employeeId, string title, DateOnly startDate, DateOnly endDate, string? notes) : base(id)
    {
        EmployeeId = employeeId;
        Title = title;
        StartDate = startDate;
        EndDate = endDate;
        Notes = notes;
        Status = ContractStatus.Active;
    }

    public Guid EmployeeId { get; private set; }
    public string Title { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string? Notes { get; private set; }
    public ContractStatus Status { get; private set; }

    public void MarkExpired()
    {
        Status = ContractStatus.Expired;
    }

    public void Terminate(string? notes)
    {
        Status = ContractStatus.Terminated;
        Notes = notes;
    }
}

