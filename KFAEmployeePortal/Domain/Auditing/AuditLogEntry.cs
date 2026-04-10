using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Auditing;

public sealed class AuditLogEntry : BaseEntity
{
    private AuditLogEntry() : base()
    {
        Action = string.Empty;
        EntityType = string.Empty;
    }

    public AuditLogEntry(
        Guid id,
        string action,
        string entityType,
        string? entityId,
        string? summary,
        string? userId,
        string? userName
    ) : base(id)
    {
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Summary = summary;
        UserId = userId;
        UserName = userName;
    }

    public string Action { get; private set; }
    public string EntityType { get; private set; }
    public string? EntityId { get; private set; }
    public string? Summary { get; private set; }
    public string? UserId { get; private set; }
    public string? UserName { get; private set; }
}
