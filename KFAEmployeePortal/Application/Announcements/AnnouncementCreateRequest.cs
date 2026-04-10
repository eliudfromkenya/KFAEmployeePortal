namespace KFAEmployeePortal.Application.Announcements;

public sealed record AnnouncementCreateRequest(
    string Title,
    string Body,
    string? AudienceRole
);

