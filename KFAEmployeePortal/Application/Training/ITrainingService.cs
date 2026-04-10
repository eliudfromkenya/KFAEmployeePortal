using KFAEmployeePortal.Domain.Training;

namespace KFAEmployeePortal.Application.Training;

public interface ITrainingService
{
    Task<IReadOnlyList<TrainingRequest>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TrainingRequest>> ListPendingAsync(CancellationToken cancellationToken = default);
    Task<TrainingRequest> RequestAsync(TrainingCreateRequest request, CancellationToken cancellationToken = default);
    Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default);
    Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default);
}

