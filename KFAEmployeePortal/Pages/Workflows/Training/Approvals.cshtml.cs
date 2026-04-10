using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Training;
using KFAEmployeePortal.Domain.Training;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Training;

[Authorize(Policy = PolicyNames.CanManageTraining)]
public sealed class ApprovalsModel : PageModel
{
    private readonly ITrainingService training;
    private readonly ICurrentUserService currentUser;

    public ApprovalsModel(ITrainingService training, ICurrentUserService currentUser)
    {
        this.training = training;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<TrainingRequest> Pending { get; private set; } = Array.Empty<TrainingRequest>();

    public async Task OnGetAsync()
    {
        Pending = await training.ListPendingAsync();
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await training.ApproveAsync(id, userId, userName);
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

        await training.RejectAsync(id, userId, userName, string.IsNullOrWhiteSpace(reason) ? "Rejected" : reason.Trim());
        return RedirectToPage();
    }
}

