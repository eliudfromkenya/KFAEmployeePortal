using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Training;
using KFAEmployeePortal.Domain.Training;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Training;

public sealed class IndexModel : PageModel
{
    private readonly ITrainingService training;
    private readonly ICurrentUserService currentUser;

    public IndexModel(ITrainingService training, ICurrentUserService currentUser)
    {
        this.training = training;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<TrainingRequest> Mine { get; private set; } = Array.Empty<TrainingRequest>();

    public async Task OnGetAsync()
    {
        var userId = currentUser.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            Mine = Array.Empty<TrainingRequest>();
            return;
        }

        Mine = await training.ListMineAsync(userId);
    }
}

