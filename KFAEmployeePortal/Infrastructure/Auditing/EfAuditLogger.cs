using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Auditing;

namespace KFAEmployeePortal.Infrastructure.Auditing;

public sealed class EfAuditLogger : IAuditLogger
{
    private readonly IAppDbContext db;

    public EfAuditLogger(IAppDbContext db)
    {
        this.db = db;
    }

    public async Task LogAsync(AuditLogRequest request, CancellationToken cancellationToken = default)
    {
        var entry = new AuditLogEntry(
            id: Guid.NewGuid(),
            action: request.Action,
            entityType: request.EntityType,
            entityId: request.EntityId,
            summary: request.Summary,
            userId: request.UserId,
            userName: request.UserName
        );

        db.AuditLogs.Add(entry);
        await db.SaveChangesAsync(cancellationToken);
    }
}

