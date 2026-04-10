using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Leave;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Leave;

public sealed class LeaveService : ILeaveService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;

    public LeaveService(IAppDbContext db, IAuditLogger audit)
    {
        this.db = db;
        this.audit = audit;
    }

    public async Task<IReadOnlyList<LeaveApplication>> ListMineAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await db.LeaveApplications
            .Where(a => a.RequesterUserId == userId)
            .OrderByDescending(a => a.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveApplication>> ListToApproveSupervisorAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await db.LeaveApplications
            .Where(a => a.Status == LeaveStatus.Submitted)
            .OrderBy(a => a.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LeaveApplication>> ListToApproveHrAsync(CancellationToken cancellationToken = default)
    {
        return await db.LeaveApplications
            .Where(a => a.Status == LeaveStatus.SupervisorApproved)
            .OrderBy(a => a.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<LeaveApplication?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await db.LeaveApplications.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<LeaveApplication> ApplyAsync(LeaveApplyRequest request, CancellationToken cancellationToken = default)
    {
        if (request.EndDate < request.StartDate)
        {
            throw new InvalidOperationException("End date cannot be before start date.");
        }

        var leaveType = await db.LeaveTypes.FirstAsync(t => t.Id == request.LeaveTypeId, cancellationToken);
        var application = LeaveApplication.Create(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            requesterUserId: request.RequesterUserId,
            requesterUserName: request.RequesterUserName,
            leaveTypeId: leaveType.Id,
            leaveTypeName: leaveType.Name,
            startDate: request.StartDate,
            endDate: request.EndDate,
            notes: request.Notes
        );

        db.LeaveApplications.Add(application);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "LeaveApplied",
                EntityType: nameof(LeaveApplication),
                EntityId: application.Id.ToString(),
                Summary: $"Leave applied {application.LeaveTypeName} {application.StartDate}..{application.EndDate}",
                UserId: request.RequesterUserId,
                UserName: request.RequesterUserName
            ),
            cancellationToken
        );

        return application;
    }

    public async Task ApproveAsSupervisorAsync(Guid id, string supervisorUserId, string supervisorUserName, CancellationToken cancellationToken = default)
    {
        var app = await db.LeaveApplications.FirstAsync(a => a.Id == id, cancellationToken);
        app.ApproveAsSupervisor(supervisorUserId, supervisorUserName);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "LeaveSupervisorApproved",
                EntityType: nameof(LeaveApplication),
                EntityId: app.Id.ToString(),
                Summary: $"Supervisor approved leave {app.LeaveTypeName}",
                UserId: supervisorUserId,
                UserName: supervisorUserName
            ),
            cancellationToken
        );
    }

    public async Task ApproveAsHrAsync(Guid id, string hrUserId, string hrUserName, CancellationToken cancellationToken = default)
    {
        var app = await db.LeaveApplications.FirstAsync(a => a.Id == id, cancellationToken);
        app.ApproveAsHr(hrUserId, hrUserName);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "LeaveHrApproved",
                EntityType: nameof(LeaveApplication),
                EntityId: app.Id.ToString(),
                Summary: $"HR approved leave {app.LeaveTypeName}",
                UserId: hrUserId,
                UserName: hrUserName
            ),
            cancellationToken
        );
    }

    public async Task RejectAsync(Guid id, string reviewerUserId, string reviewerUserName, string reason, CancellationToken cancellationToken = default)
    {
        var app = await db.LeaveApplications.FirstAsync(a => a.Id == id, cancellationToken);
        app.Reject(reviewerUserId, reviewerUserName, reason);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "LeaveRejected",
                EntityType: nameof(LeaveApplication),
                EntityId: app.Id.ToString(),
                Summary: $"Leave rejected: {reason}",
                UserId: reviewerUserId,
                UserName: reviewerUserName
            ),
            cancellationToken
        );
    }
}

