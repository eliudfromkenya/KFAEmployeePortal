using KFAEmployeePortal.Application.Attendance;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Domain.Attendance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Attendance;

[Authorize(Policy = PolicyNames.CanManageAttendance)]
public sealed class ApprovalsModel : PageModel
{
    private readonly IAttendanceService attendance;
    private readonly ICurrentUserService currentUser;

    public ApprovalsModel(IAttendanceService attendance, ICurrentUserService currentUser)
    {
        this.attendance = attendance;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<AttendanceRecord> Pending { get; private set; } = Array.Empty<AttendanceRecord>();

    public async Task OnGetAsync()
    {
        Pending = await attendance.ListPendingAsync();
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await attendance.ApproveAsync(id, userId, userName);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRejectAsync(Guid id, string? reason)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await attendance.RejectAsync(id, userId, userName, string.IsNullOrWhiteSpace(reason) ? "Rejected" : reason.Trim());
        return RedirectToPage();
    }
}

