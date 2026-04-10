using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Exit;

public sealed class ExitRequest : BaseEntity
{
    private ExitRequest() : base()
    {
        Reason = string.Empty;
        Status = ExitStatus.Submitted;
        RequesterUserId = string.Empty;
        RequesterUserName = string.Empty;
    }

    public ExitRequest(Guid id, Guid employeeId, DateOnly lastWorkingDate, string reason, string requesterUserId, string requesterUserName) : base(id)
    {
        EmployeeId = employeeId;
        LastWorkingDate = lastWorkingDate;
        Reason = reason;
        RequesterUserId = requesterUserId;
        RequesterUserName = requesterUserName;
        Status = ExitStatus.Submitted;
    }

    public Guid EmployeeId { get; private set; }
    public DateOnly LastWorkingDate { get; private set; }
    public string Reason { get; private set; }
    public string RequesterUserId { get; private set; }
    public string RequesterUserName { get; private set; }
    public ExitStatus Status { get; private set; }
    public string? ApprovedByUserId { get; private set; }
    public string? ApprovedByUserName { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public string? RejectedByUserId { get; private set; }
    public string? RejectedByUserName { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }

    public void Approve(string userId, string userName)
    {
        if (Status != ExitStatus.Submitted)
        {
            throw new InvalidOperationException("Exit request is not awaiting approval.");
        }

        Status = ExitStatus.Approved;
        ApprovedByUserId = userId;
        ApprovedByUserName = userName;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string userId, string userName, string reason)
    {
        if (Status != ExitStatus.Submitted)
        {
            throw new InvalidOperationException("Exit request is not awaiting approval.");
        }

        Status = ExitStatus.Rejected;
        RejectedByUserId = userId;
        RejectedByUserName = userName;
        RejectedAtUtc = DateTime.UtcNow;
        RejectionReason = reason;
    }
}

