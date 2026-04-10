using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Leave;
using KFAEmployeePortal.Domain.Leave;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Leave;

public sealed class DetailsModel : PageModel
{
    private readonly ILeaveService leave;
    private readonly ICurrentUserService currentUser;
    private readonly IAuthorizationService authorization;

    public DetailsModel(ILeaveService leave, ICurrentUserService currentUser, IAuthorizationService authorization)
    {
        this.leave = leave;
        this.currentUser = currentUser;
        this.authorization = authorization;
    }

    public LeaveApplication Application { get; private set; } = null!;
    public bool CanApproveSupervisor { get; private set; }
    public bool CanApproveHr { get; private set; }
    public bool CanReject { get; private set; }

    [BindProperty]
    public string RejectReason { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var app = await leave.GetAsync(id);
        if (app is null)
        {
            return NotFound();
        }

        Application = app;

        CanApproveSupervisor = (await authorization.AuthorizeAsync(User, PolicyNames.CanApproveLeaveAsSupervisor)).Succeeded && Application.Status == LeaveStatus.Submitted;
        CanApproveHr = (await authorization.AuthorizeAsync(User, PolicyNames.CanApproveLeaveAsHr)).Succeeded && Application.Status == LeaveStatus.SupervisorApproved;
        CanReject = CanApproveSupervisor || CanApproveHr;

        return Page();
    }

    public async Task<IActionResult> OnPostSupervisorApproveAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await leave.ApproveAsSupervisorAsync(id, userId, userName);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostHrApproveAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await leave.ApproveAsHrAsync(id, userId, userName);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRejectAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(RejectReason))
        {
            RejectReason = "Rejected";
        }

        await leave.RejectAsync(id, userId, userName, RejectReason.Trim());
        return RedirectToPage(new { id });
    }
}

