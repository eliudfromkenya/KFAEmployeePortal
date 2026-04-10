using KFAEmployeePortal.Domain.Announcements;

namespace KFAEmployeePortal.Application.Announcements;

public interface IAnnouncementService
{
    Task<IReadOnlyList<Announcement>> ListLatestForRolesAsync(IReadOnlyCollection<string> roles, int take = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Announcement>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<Announcement> PublishAsync(AnnouncementCreateRequest request, CancellationToken cancellationToken = default);
}

