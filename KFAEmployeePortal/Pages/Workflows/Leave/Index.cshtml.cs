using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Leave;
using KFAEmployeePortal.Domain.Leave;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Leave;

public sealed class IndexModel : PageModel
{
    private readonly ILeaveService leave;
    private readonly ICurrentUserService currentUser;

    public IndexModel(ILeaveService leave, ICurrentUserService currentUser)
    {
        this.leave = leave;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<LeaveApplication> MyApplications { get; private set; } = Array.Empty<LeaveApplication>();

    public async Task OnGetAsync()
    {
        var userId = currentUser.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            MyApplications = Array.Empty<LeaveApplication>();
            return;
        }

        MyApplications = await leave.ListMineAsync(userId);
    }
}

