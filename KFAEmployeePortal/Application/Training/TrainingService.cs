using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Training;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Training;

public sealed class TrainingService : ITrainingService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;

    public TrainingService(IAppDbContext db, IAuditLogger audit)
    {
        this.db = db;
        this.audit = audit;
    }

    public async Task<IReadOnlyList<TrainingRequest>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default)
    {
        return await db.TrainingRequests
            .Where(t => t.RequesterUserId == requesterUserId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TrainingRequest>> ListPendingAsync(CancellationToken cancellationToken = default)
    {
        return await db.TrainingRequests
            .Where(t => t.Status == TrainingStatus.Submitted)
            .OrderBy(t => t.StartDate)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<TrainingRequest> RequestAsync(TrainingCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.EndDate < request.StartDate)
        {
            throw new InvalidOperationException("Training end date cannot be before start date.");
        }

        var tr = new TrainingRequest(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            courseName: request.CourseName.Trim(),
            startDate: request.StartDate,
            endDate: request.EndDate,
            budgetAmount: request.BudgetAmount,
            requesterUserId: request.RequesterUserId,
            requesterUserName: request.RequesterUserName
        );

        db.TrainingRequests.Add(tr);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TrainingRequested",
                EntityType: nameof(TrainingRequest),
                EntityId: tr.Id.ToString(),
                Summary: $"Training requested {tr.CourseName}",
                UserId: request.RequesterUserId,
                UserName: request.RequesterUserName
            ),
            cancellationToken
        );

        return tr;
    }

    public async Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default)
    {
        var tr = await db.TrainingRequests.FirstAsync(t => t.Id == id, cancellationToken);
        tr.Approve(approverUserId, approverUserName);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TrainingApproved",
                EntityType: nameof(TrainingRequest),
                EntityId: tr.Id.ToString(),
                Summary: $"Training approved {tr.CourseName}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }

    public async Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default)
    {
        var tr = await db.TrainingRequests.FirstAsync(t => t.Id == id, cancellationToken);
        tr.Reject(approverUserId, approverUserName, reason);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TrainingRejected",
                EntityType: nameof(TrainingRequest),
                EntityId: tr.Id.ToString(),
                Summary: $"Training rejected: {reason}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }
}

