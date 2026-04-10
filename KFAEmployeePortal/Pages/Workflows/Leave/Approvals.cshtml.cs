using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Leave;
using KFAEmployeePortal.Domain.Leave;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Leave;

public sealed class ApprovalsModel : PageModel
{
    private readonly ILeaveService leave;
    private readonly ICurrentUserService currentUser;

    public ApprovalsModel(ILeaveService leave, ICurrentUserService currentUser)
    {
        this.leave = leave;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<LeaveApplication> SupervisorQueue { get; private set; } = Array.Empty<LeaveApplication>();
    public IReadOnlyList<LeaveApplication> HrQueue { get; private set; } = Array.Empty<LeaveApplication>();

    public async Task OnGetAsync()
    {
        var userId = currentUser.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            SupervisorQueue = Array.Empty<LeaveApplication>();
            HrQueue = Array.Empty<LeaveApplication>();
            return;
        }

        SupervisorQueue = await leave.ListToApproveSupervisorAsync(userId);
        HrQueue = await leave.ListToApproveHrAsync();
    }
}

