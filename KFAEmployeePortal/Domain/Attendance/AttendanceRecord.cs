using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Attendance;

public sealed class AttendanceRecord : BaseEntity
{
    private AttendanceRecord() : base()
    {
        ShiftCode = string.Empty;
        Status = AttendanceStatus.Submitted;
        RequesterUserId = string.Empty;
        RequesterUserName = string.Empty;
    }

    public AttendanceRecord(Guid id, Guid employeeId, DateOnly workDate, string shiftCode, string? exceptionReason, string requesterUserId, string requesterUserName) : base(id)
    {
        EmployeeId = employeeId;
        WorkDate = workDate;
        ShiftCode = shiftCode;
        ExceptionReason = exceptionReason;
        RequesterUserId = requesterUserId;
        RequesterUserName = requesterUserName;
        Status = AttendanceStatus.Submitted;
    }

    public Guid EmployeeId { get; private set; }
    public DateOnly WorkDate { get; private set; }
    public string ShiftCode { get; private set; }
    public string? ExceptionReason { get; private set; }
    public string RequesterUserId { get; private set; }
    public string RequesterUserName { get; private set; }
    public AttendanceStatus Status { get; private set; }
    public string? ApprovedByUserId { get; private set; }
    public string? ApprovedByUserName { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public string? RejectedByUserId { get; private set; }
    public string? RejectedByUserName { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }

    public void Approve(string userId, string userName)
    {
        if (Status != AttendanceStatus.Submitted)
        {
            throw new InvalidOperationException("Attendance record is not awaiting approval.");
        }

        Status = AttendanceStatus.Approved;
        ApprovedByUserId = userId;
        ApprovedByUserName = userName;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string userId, string userName, string reason)
    {
        if (Status != AttendanceStatus.Submitted)
        {
            throw new InvalidOperationException("Attendance record is not awaiting approval.");
        }

        Status = AttendanceStatus.Rejected;
        RejectedByUserId = userId;
        RejectedByUserName = userName;
        RejectedAtUtc = DateTime.UtcNow;
        RejectionReason = reason;
    }
}

