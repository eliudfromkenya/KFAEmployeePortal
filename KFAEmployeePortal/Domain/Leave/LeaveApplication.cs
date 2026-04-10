using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Leave;

public sealed class LeaveApplication : BaseEntity
{
    private LeaveApplication() : base()
    {
        RequesterUserId = string.Empty;
        RequesterUserName = string.Empty;
        LeaveTypeName = string.Empty;
        Status = LeaveStatus.Draft;
    }

    private LeaveApplication(
        Guid id,
        Guid employeeId,
        string requesterUserId,
        string requesterUserName,
        Guid leaveTypeId,
        string leaveTypeName,
        DateOnly startDate,
        DateOnly endDate,
        string? notes
    ) : base(id)
    {
        EmployeeId = employeeId;
        RequesterUserId = requesterUserId;
        RequesterUserName = requesterUserName;
        LeaveTypeId = leaveTypeId;
        LeaveTypeName = leaveTypeName;
        StartDate = startDate;
        EndDate = endDate;
        Notes = notes;
        Status = LeaveStatus.Submitted;
    }

    public Guid EmployeeId { get; private set; }
    public string RequesterUserId { get; private set; }
    public string RequesterUserName { get; private set; }
    public Guid LeaveTypeId { get; private set; }
    public string LeaveTypeName { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string? Notes { get; private set; }
    public LeaveStatus Status { get; private set; }
    public string? SupervisorApprovedByUserId { get; private set; }
    public string? SupervisorApprovedByUserName { get; private set; }
    public DateTime? SupervisorApprovedAtUtc { get; private set; }
    public string? HrApprovedByUserId { get; private set; }
    public string? HrApprovedByUserName { get; private set; }
    public DateTime? HrApprovedAtUtc { get; private set; }
    public string? RejectedByUserId { get; private set; }
    public string? RejectedByUserName { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }

    public static LeaveApplication Create(
        Guid id,
        Guid employeeId,
        string requesterUserId,
        string requesterUserName,
        Guid leaveTypeId,
        string leaveTypeName,
        DateOnly startDate,
        DateOnly endDate,
        string? notes
    )
    {
        return new LeaveApplication(id, employeeId, requesterUserId, requesterUserName, leaveTypeId, leaveTypeName, startDate, endDate, notes);
    }

    public void ApproveAsSupervisor(string userId, string userName)
    {
        if (Status != LeaveStatus.Submitted)
        {
            throw new InvalidOperationException("Leave application is not awaiting supervisor approval.");
        }

        Status = LeaveStatus.SupervisorApproved;
        SupervisorApprovedByUserId = userId;
        SupervisorApprovedByUserName = userName;
        SupervisorApprovedAtUtc = DateTime.UtcNow;
    }

    public void ApproveAsHr(string userId, string userName)
    {
        if (Status != LeaveStatus.SupervisorApproved)
        {
            throw new InvalidOperationException("Leave application is not awaiting HR approval.");
        }

        Status = LeaveStatus.HrApproved;
        HrApprovedByUserId = userId;
        HrApprovedByUserName = userName;
        HrApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string userId, string userName, string reason)
    {
        if (Status is LeaveStatus.HrApproved)
        {
            throw new InvalidOperationException("Approved leave application cannot be rejected.");
        }

        Status = LeaveStatus.Rejected;
        RejectedByUserId = userId;
        RejectedByUserName = userName;
        RejectedAtUtc = DateTime.UtcNow;
        RejectionReason = reason;
    }
}
