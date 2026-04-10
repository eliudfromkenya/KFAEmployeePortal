using KFAEmployeePortal.Domain.Employees;
using KFAEmployeePortal.Domain.Leave;

namespace KFAEmployeePortal.Tests;

public sealed class UnitTest1
{
    [Fact]
    public void Employee_UpdateProfile_UpdatesFields()
    {
        var emp = new Employee(
            id: Guid.NewGuid(),
            payrollNo: "P001",
            fullName: "Jane Doe",
            nationalId: "12345678",
            kraPin: "A000000000A",
            nssfNo: "NSSF1",
            nhifNo: "NHIF1",
            email: "jane@example.com",
            phone: "0700000000",
            organizationUnitId: null,
            employmentType: EmploymentType.Permanent
        );

        emp.UpdateProfile("Jane D.", "jane.d@example.com", "0711111111", null, EmploymentType.Contract);

        Assert.Equal("Jane D.", emp.FullName);
        Assert.Equal("jane.d@example.com", emp.Email);
        Assert.Equal("0711111111", emp.Phone);
        Assert.Equal(EmploymentType.Contract, emp.EmploymentType);
    }

    [Fact]
    public void LeaveApplication_ApproveAndReject_EnforcesWorkflow()
    {
        var app = LeaveApplication.Create(
            id: Guid.NewGuid(),
            employeeId: Guid.NewGuid(),
            requesterUserId: "u1",
            requesterUserName: "User One",
            leaveTypeId: Guid.NewGuid(),
            leaveTypeName: "Annual Leave",
            startDate: new DateOnly(2026, 1, 1),
            endDate: new DateOnly(2026, 1, 2),
            notes: "Test"
        );

        Assert.Equal(LeaveStatus.Submitted, app.Status);

        app.ApproveAsSupervisor("s1", "Supervisor");
        Assert.Equal(LeaveStatus.SupervisorApproved, app.Status);

        app.ApproveAsHr("hr1", "HR");
        Assert.Equal(LeaveStatus.HrApproved, app.Status);

        Assert.Throws<InvalidOperationException>(() => app.Reject("x", "X", "No"));
    }
}
