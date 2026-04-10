using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Announcements;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Domain.Announcements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Admin;

[Authorize(Policy = PolicyNames.CanManageAnnouncements)]
public sealed class AnnouncementsModel : PageModel
{
    private readonly IAnnouncementService announcements;

    public AnnouncementsModel(IAnnouncementService announcements)
    {
        this.announcements = announcements;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<Announcement> All { get; private set; } = Array.Empty<Announcement>();

    public async Task OnGetAsync()
    {
        All = await announcements.ListAllAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await OnGetAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        await announcements.PublishAsync(
            new AnnouncementCreateRequest(
                Title: Input.Title,
                Body: Input.Body,
                AudienceRole: string.IsNullOrWhiteSpace(Input.AudienceRole) ? null : Input.AudienceRole
            )
        );

        return RedirectToPage();
    }

    public sealed class InputModel
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(4000)]
        public string Body { get; set; } = string.Empty;

        [MaxLength(64)]
        public string? AudienceRole { get; set; }
    }
}

