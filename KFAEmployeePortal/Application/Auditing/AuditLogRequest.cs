namespace KFAEmployeePortal.Application.Auditing;

public sealed record AuditLogRequest(
    string Action,
    string EntityType,
    string? EntityId,
    string? Summary,
    string? UserId,
    string? UserName
);

