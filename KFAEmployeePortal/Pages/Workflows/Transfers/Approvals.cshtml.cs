using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Transfers;
using KFAEmployeePortal.Domain.Transfers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Transfers;

[Authorize(Policy = PolicyNames.CanManageTransfers)]
public sealed class ApprovalsModel : PageModel
{
    private readonly ITransferService transfers;
    private readonly ICurrentUserService currentUser;

    public ApprovalsModel(ITransferService transfers, ICurrentUserService currentUser)
    {
        this.transfers = transfers;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<TransferRequest> Pending { get; private set; } = Array.Empty<TransferRequest>();

    public async Task OnGetAsync()
    {
        Pending = await transfers.ListPendingAsync();
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await transfers.ApproveAsync(id, userId, userName);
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

        await transfers.RejectAsync(id, userId, userName, string.IsNullOrWhiteSpace(reason) ? "Rejected" : reason.Trim());
        return RedirectToPage();
    }
}

