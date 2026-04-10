using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Transfers;
using KFAEmployeePortal.Domain.Organization;
using KFAEmployeePortal.Domain.Transfers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Transfers;

public sealed class IndexModel : PageModel
{
    private readonly ITransferService transfers;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;
    private Dictionary<Guid, string> orgLookup = new();

    public IndexModel(ITransferService transfers, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.transfers = transfers;
        this.db = db;
        this.currentUser = currentUser;
    }

    public IReadOnlyList<TransferRequest> Mine { get; private set; } = Array.Empty<TransferRequest>();

    public string ResolveOrg(Guid? id)
    {
        if (!id.HasValue) return "-";
        return orgLookup.TryGetValue(id.Value, out var name) ? name : id.Value.ToString();
    }

    public async Task OnGetAsync()
    {
        var userId = currentUser.GetUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            Mine = Array.Empty<TransferRequest>();
            return;
        }

        Mine = await transfers.ListMineAsync(userId);
        orgLookup = await db.OrganizationUnits
            .Select(o => new { o.Id, Key = $"{o.Type}: {o.Name}" })
            .ToDictionaryAsync(x => x.Id, x => x.Key);
    }
}

