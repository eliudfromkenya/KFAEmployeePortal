using KFAEmployeePortal.Domain.Attendance;
using Xunit;

namespace KFAEmployeePortal.Tests.Domain;

public sealed class AttendanceRecordTests
{
    [Fact]
    public void Approve_MovesToApproved()
    {
        var r = new AttendanceRecord(
            id: Guid.NewGuid(),
            employeeId: Guid.NewGuid(),
            workDate: new DateOnly(2026, 1, 10),
            shiftCode: "DAY",
            exceptionReason: "Late",
            requesterUserId: "u1",
            requesterUserName: "User1"
        );

        r.Approve("a1", "Approver");
        Assert.Equal(AttendanceStatus.Approved, r.Status);
        Assert.Equal("a1", r.ApprovedByUserId);
    }

    [Fact]
    public void Reject_MovesToRejected()
    {
        var r = new AttendanceRecord(
            id: Guid.NewGuid(),
            employeeId: Guid.NewGuid(),
            workDate: new DateOnly(2026, 1, 10),
            shiftCode: "DAY",
            exceptionReason: null,
            requesterUserId: "u1",
            requesterUserName: "User1"
        );

        r.Reject("a1", "Approver", "Invalid");
        Assert.Equal(AttendanceStatus.Rejected, r.Status);
        Assert.Equal("Invalid", r.RejectionReason);
    }
}

