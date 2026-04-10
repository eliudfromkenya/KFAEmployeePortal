using KFAEmployeePortal.Domain.Leave;

namespace KFAEmployeePortal.Application.Leave;

public interface ILeaveService
{
    Task<IReadOnlyList<LeaveApplication>> ListMineAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaveApplication>> ListToApproveSupervisorAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaveApplication>> ListToApproveHrAsync(CancellationToken cancellationToken = default);
    Task<LeaveApplication?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LeaveApplication> ApplyAsync(LeaveApplyRequest request, CancellationToken cancellationToken = default);
    Task ApproveAsSupervisorAsync(Guid id, string supervisorUserId, string supervisorUserName, CancellationToken cancellationToken = default);
    Task ApproveAsHrAsync(Guid id, string hrUserId, string hrUserName, CancellationToken cancellationToken = default);
    Task RejectAsync(Guid id, string reviewerUserId, string reviewerUserName, string reason, CancellationToken cancellationToken = default);
}

