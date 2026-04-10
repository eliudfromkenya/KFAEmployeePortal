using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Contracts;
using KFAEmployeePortal.Domain.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Contracts;

[Authorize(Policy = PolicyNames.CanManageContracts)]
public sealed class IndexModel : PageModel
{
    private readonly IContractService contracts;

    public IndexModel(IContractService contracts)
    {
        this.contracts = contracts;
    }

    public IReadOnlyList<EmploymentContract> Contracts { get; private set; } = Array.Empty<EmploymentContract>();

    public async Task OnGetAsync()
    {
        Contracts = await contracts.ListAllAsync();
    }
}

