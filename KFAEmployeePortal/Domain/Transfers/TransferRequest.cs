using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Transfers;

public sealed class TransferRequest : BaseEntity
{
    private TransferRequest() : base()
    {
        Status = TransferStatus.Submitted;
        RequesterUserId = string.Empty;
        RequesterUserName = string.Empty;
    }

    public TransferRequest(Guid id, Guid employeeId, Guid? fromOrganizationUnitId, Guid? toOrganizationUnitId, DateOnly effectiveDate, string? notes, string requesterUserId, string requesterUserName) : base(id)
    {
        EmployeeId = employeeId;
        FromOrganizationUnitId = fromOrganizationUnitId;
        ToOrganizationUnitId = toOrganizationUnitId;
        EffectiveDate = effectiveDate;
        Notes = notes;
        RequesterUserId = requesterUserId;
        RequesterUserName = requesterUserName;
        Status = TransferStatus.Submitted;
    }

    public Guid EmployeeId { get; private set; }
    public Guid? FromOrganizationUnitId { get; private set; }
    public Guid? ToOrganizationUnitId { get; private set; }
    public DateOnly EffectiveDate { get; private set; }
    public string? Notes { get; private set; }
    public string RequesterUserId { get; private set; }
    public string RequesterUserName { get; private set; }
    public TransferStatus Status { get; private set; }
    public string? ApprovedByUserId { get; private set; }
    public string? ApprovedByUserName { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public string? RejectedByUserId { get; private set; }
    public string? RejectedByUserName { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }

    public void Approve(string userId, string userName)
    {
        if (Status != TransferStatus.Submitted)
        {
            throw new InvalidOperationException("Transfer request is not awaiting approval.");
        }

        Status = TransferStatus.Approved;
        ApprovedByUserId = userId;
        ApprovedByUserName = userName;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string userId, string userName, string reason)
    {
        if (Status != TransferStatus.Submitted)
        {
            throw new InvalidOperationException("Transfer request is not awaiting approval.");
        }

        Status = TransferStatus.Rejected;
        RejectedByUserId = userId;
        RejectedByUserName = userName;
        RejectedAtUtc = DateTime.UtcNow;
        RejectionReason = reason;
    }
}

