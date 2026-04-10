using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Tasks;

public sealed class TaskService : ITaskService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;
    private readonly ICurrentUserService currentUser;

    public TaskService(IAppDbContext db, IAuditLogger audit, ICurrentUserService currentUser)
    {
        this.db = db;
        this.audit = audit;
        this.currentUser = currentUser;
    }

    public async Task<IReadOnlyList<TaskItem>> ListMineAsync(string userId, int take = 20, CancellationToken cancellationToken = default)
    {
        return await db.Tasks
            .Where(t => t.OwnerUserId == userId)
            .OrderBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskItem>> ListAllAsync(int take = 200, CancellationToken cancellationToken = default)
    {
        return await db.Tasks
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem> CreateAsync(TaskCreateRequest request, CancellationToken cancellationToken = default)
    {
        var item = new TaskItem(
            id: Guid.NewGuid(),
            title: request.Title.Trim(),
            description: request.Description?.Trim(),
            dueDate: request.DueDate,
            ownerUserId: request.OwnerUserId,
            ownerUserName: request.OwnerUserName
        );

        db.Tasks.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TaskCreated",
                EntityType: nameof(TaskItem),
                EntityId: item.Id.ToString(),
                Summary: $"Created task {item.Title} for {item.OwnerUserName}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return item;
    }

    public async Task UpdateStatusAsync(TaskUpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        var item = await db.Tasks.FirstAsync(t => t.Id == request.Id, cancellationToken);
        if (request.Status == TaskItemStatus.Open)
        {
            throw new InvalidOperationException("Cannot reset task to Open.");
        }

        if (request.Status == TaskItemStatus.InProgress)
        {
            item.MarkInProgress();
        }
        else
        {
            item.MarkDone();
        }

        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "TaskStatusUpdated",
                EntityType: nameof(TaskItem),
                EntityId: item.Id.ToString(),
                Summary: $"Updated task {item.Title} to {item.Status}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );
    }
}
