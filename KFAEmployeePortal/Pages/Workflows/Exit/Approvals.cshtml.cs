using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Exit;
using KFAEmployeePortal.Domain.Exit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Exit;

[Authorize(Policy = PolicyNames.CanManageExit)]
public sealed class ApprovalsModel : PageModel
{
    private readonly IExitService exits;
    private readonly ICurrentUserService currentUser;

    public ApprovalsModel(IExitService exits, ICurrentUserService currentUser)
    {
        this.exits = exits;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<ExitRequest> Pending { get; private set; } = Array.Empty<ExitRequest>();

    public async Task OnGetAsync()
    {
        Pending = await exits.ListPendingAsync();
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await exits.ApproveAsync(id, userId, userName);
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

        await exits.RejectAsync(id, userId, userName, string.IsNullOrWhiteSpace(reason) ? "Rejected" : reason.Trim());
        return RedirectToPage();
    }
}

