using KFAEmployeePortal.Application.Attendance;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Domain.Attendance;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Attendance;

public sealed class IndexModel : PageModel
{
    private readonly IAttendanceService attendance;
    private readonly ICurrentUserService currentUser;

    public IndexModel(IAttendanceService attendance, ICurrentUserService currentUser)
    {
        this.attendance = attendance;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<AttendanceRecord> Mine { get; private set; } = Array.Empty<AttendanceRecord>();

    public async Task OnGetAsync()
    {
        var userId = currentUser.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            Mine = Array.Empty<AttendanceRecord>();
            return;
        }

        Mine = await attendance.ListMineAsync(userId);
    }
}

