using KFAEmployeePortal.Domain.Attendance;

namespace KFAEmployeePortal.Application.Attendance;

public interface IAttendanceService
{
    Task<IReadOnlyList<AttendanceRecord>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AttendanceRecord>> ListPendingAsync(CancellationToken cancellationToken = default);
    Task<AttendanceRecord> SubmitAsync(AttendanceSubmitRequest request, CancellationToken cancellationToken = default);
    Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default);
    Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default);
}

