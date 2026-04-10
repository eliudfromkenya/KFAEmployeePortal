using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Announcements;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Announcements;

public sealed class AnnouncementService : IAnnouncementService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;
    private readonly ICurrentUserService currentUser;

    public AnnouncementService(IAppDbContext db, IAuditLogger audit, ICurrentUserService currentUser)
    {
        this.db = db;
        this.audit = audit;
        this.currentUser = currentUser;
    }

    public async Task<IReadOnlyList<Announcement>> ListLatestForRolesAsync(IReadOnlyCollection<string> roles, int take = 10, CancellationToken cancellationToken = default)
    {
        var q = db.Announcements.AsQueryable();
        q = q.Where(a => a.AudienceRole == null || roles.Contains(a.AudienceRole));
        return await q.OrderByDescending(a => a.PublishedAtUtc).Take(take).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Announcement>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Announcements.OrderByDescending(a => a.PublishedAtUtc).Take(200).ToListAsync(cancellationToken);
    }

    public async Task<Announcement> PublishAsync(AnnouncementCreateRequest request, CancellationToken cancellationToken = default)
    {
        var announcement = new Announcement(
            id: Guid.NewGuid(),
            title: request.Title.Trim(),
            body: request.Body.Trim(),
            audienceRole: string.IsNullOrWhiteSpace(request.AudienceRole) ? null : request.AudienceRole.Trim(),
            publishedAtUtc: DateTime.UtcNow
        );

        db.Announcements.Add(announcement);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "AnnouncementPublished",
                EntityType: nameof(Announcement),
                EntityId: announcement.Id.ToString(),
                Summary: $"Published announcement {announcement.Title}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return announcement;
    }
}

