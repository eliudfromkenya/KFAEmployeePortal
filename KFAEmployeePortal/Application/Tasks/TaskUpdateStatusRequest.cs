using KFAEmployeePortal.Domain.Tasks;

namespace KFAEmployeePortal.Application.Tasks;

public sealed record TaskUpdateStatusRequest(
    Guid Id,
    TaskItemStatus Status
);
