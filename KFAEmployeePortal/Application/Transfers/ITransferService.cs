using KFAEmployeePortal.Domain.Transfers;

namespace KFAEmployeePortal.Application.Transfers;

public interface ITransferService
{
    Task<IReadOnlyList<TransferRequest>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferRequest>> ListPendingAsync(CancellationToken cancellationToken = default);
    Task<TransferRequest> RequestAsync(TransferCreateRequest request, CancellationToken cancellationToken = default);
    Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default);
    Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default);
}

