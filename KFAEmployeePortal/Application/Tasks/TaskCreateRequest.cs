namespace KFAEmployeePortal.Application.Tasks;

public sealed record TaskCreateRequest(
    string Title,
    string? Description,
    DateOnly? DueDate,
    string OwnerUserId,
    string OwnerUserName
);

