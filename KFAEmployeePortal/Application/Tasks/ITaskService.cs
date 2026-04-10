using KFAEmployeePortal.Domain.Tasks;

namespace KFAEmployeePortal.Application.Tasks;

public interface ITaskService
{
    Task<IReadOnlyList<TaskItem>> ListMineAsync(string userId, int take = 20, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskItem>> ListAllAsync(int take = 200, CancellationToken cancellationToken = default);
    Task<TaskItem> CreateAsync(TaskCreateRequest request, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(TaskUpdateStatusRequest request, CancellationToken cancellationToken = default);
}

