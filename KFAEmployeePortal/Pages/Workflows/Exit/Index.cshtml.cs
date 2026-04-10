using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Exit;
using KFAEmployeePortal.Domain.Exit;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Exit;

public sealed class IndexModel : PageModel
{
    private readonly IExitService exits;
    private readonly ICurrentUserService currentUser;

    public IndexModel(IExitService exits, ICurrentUserService currentUser)
    {
        this.exits = exits;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<ExitRequest> Mine { get; private set; } = Array.Empty<ExitRequest>();

    public async Task OnGetAsync()
    {
        var userId = currentUser.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            Mine = Array.Empty<ExitRequest>();
            return;
        }

        Mine = await exits.ListMineAsync(userId);
    }
}

