namespace KFAEmployeePortal.Application.Auditing;

public interface IAuditLogger
{
    Task LogAsync(AuditLogRequest request, CancellationToken cancellationToken = default);
}

