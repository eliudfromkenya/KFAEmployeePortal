using KFAEmployeePortal.Domain.Exit;

namespace KFAEmployeePortal.Application.Exit;

public interface IExitService
{
    Task<IReadOnlyList<ExitRequest>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExitRequest>> ListPendingAsync(CancellationToken cancellationToken = default);
    Task<ExitRequest> RequestAsync(ExitCreateRequest request, CancellationToken cancellationToken = default);
    Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default);
    Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default);
}

