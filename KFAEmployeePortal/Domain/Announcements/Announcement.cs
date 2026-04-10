using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Announcements;

public sealed class Announcement : BaseEntity
{
    private Announcement() : base()
    {
        Title = string.Empty;
        Body = string.Empty;
    }

    public Announcement(Guid id, string title, string body, string? audienceRole, DateTime publishedAtUtc) : base(id)
    {
        Title = title;
        Body = body;
        AudienceRole = audienceRole;
        PublishedAtUtc = publishedAtUtc;
    }

    public string Title { get; private set; }
    public string Body { get; private set; }
    public string? AudienceRole { get; private set; }
    public DateTime PublishedAtUtc { get; private set; }

    public void Update(string title, string body, string? audienceRole)
    {
        Title = title;
        Body = body;
        AudienceRole = audienceRole;
    }
}

