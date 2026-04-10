using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Exit;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Exit;

public sealed class ExitService : IExitService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;

    public ExitService(IAppDbContext db, IAuditLogger audit)
    {
        this.db = db;
        this.audit = audit;
    }

    public async Task<IReadOnlyList<ExitRequest>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default)
    {
        return await db.ExitRequests
            .Where(e => e.RequesterUserId == requesterUserId)
            .OrderByDescending(e => e.CreatedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExitRequest>> ListPendingAsync(CancellationToken cancellationToken = default)
    {
        return await db.ExitRequests
            .Where(e => e.Status == ExitStatus.Submitted)
            .OrderBy(e => e.LastWorkingDate)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<ExitRequest> RequestAsync(ExitCreateRequest request, CancellationToken cancellationToken = default)
    {
        var exit = new ExitRequest(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            lastWorkingDate: request.LastWorkingDate,
            reason: request.Reason.Trim(),
            requesterUserId: request.RequesterUserId,
            requesterUserName: request.RequesterUserName
        );

        db.ExitRequests.Add(exit);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "ExitRequested",
                EntityType: nameof(ExitRequest),
                EntityId: exit.Id.ToString(),
                Summary: $"Exit requested last day {exit.LastWorkingDate}",
                UserId: request.RequesterUserId,
                UserName: request.RequesterUserName
            ),
            cancellationToken
        );

        return exit;
    }

    public async Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default)
    {
        var exit = await db.ExitRequests.FirstAsync(e => e.Id == id, cancellationToken);
        exit.Approve(approverUserId, approverUserName);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "ExitApproved",
                EntityType: nameof(ExitRequest),
                EntityId: exit.Id.ToString(),
                Summary: $"Exit approved last day {exit.LastWorkingDate}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }

    public async Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default)
    {
        var exit = await db.ExitRequests.FirstAsync(e => e.Id == id, cancellationToken);
        exit.Reject(approverUserId, approverUserName, reason);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "ExitRejected",
                EntityType: nameof(ExitRequest),
                EntityId: exit.Id.ToString(),
                Summary: $"Exit rejected: {reason}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }
}

