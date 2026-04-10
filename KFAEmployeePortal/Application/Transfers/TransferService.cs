using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Transfers;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Transfers;

public sealed class TransferService : ITransferService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;

    public TransferService(IAppDbContext db, IAuditLogger audit)
    {
        this.db = db;
        this.audit = audit;
    }

    public async Task<IReadOnlyList<TransferRequest>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default)
    {
        return await db.TransferRequests
            .Where(t => t.RequesterUserId == requesterUserId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TransferRequest>> ListPendingAsync(CancellationToken cancellationToken = default)
    {
        return await db.TransferRequests
            .Where(t => t.Status == TransferStatus.Submitted)
            .OrderBy(t => t.EffectiveDate)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<TransferRequest> RequestAsync(TransferCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tr = new TransferRequest(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            fromOrganizationUnitId: request.FromOrganizationUnitId,
            toOrganizationUnitId: request.ToOrganizationUnitId,
            effectiveDate: request.EffectiveDate,
            notes: request.Notes?.Trim(),
            requesterUserId: request.RequesterUserId,
            requesterUserName: request.RequesterUserName
        );

        db.TransferRequests.Add(tr);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TransferRequested",
                EntityType: nameof(TransferRequest),
                EntityId: tr.Id.ToString(),
                Summary: $"Transfer requested effective {tr.EffectiveDate}",
                UserId: request.RequesterUserId,
                UserName: request.RequesterUserName
            ),
            cancellationToken
        );

        return tr;
    }

    public async Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default)
    {
        var tr = await db.TransferRequests.FirstAsync(t => t.Id == id, cancellationToken);
        tr.Approve(approverUserId, approverUserName);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TransferApproved",
                EntityType: nameof(TransferRequest),
                EntityId: tr.Id.ToString(),
                Summary: $"Transfer approved effective {tr.EffectiveDate}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }

    public async Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default)
    {
        var tr = await db.TransferRequests.FirstAsync(t => t.Id == id, cancellationToken);
        tr.Reject(approverUserId, approverUserName, reason);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TransferRejected",
                EntityType: nameof(TransferRequest),
                EntityId: tr.Id.ToString(),
                Summary: $"Transfer rejected: {reason}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }
}

