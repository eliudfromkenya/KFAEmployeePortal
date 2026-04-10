using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Cases;
using KFAEmployeePortal.Domain.Cases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Workflows.Cases;

[Authorize(Policy = PolicyNames.CanManageCases)]
public sealed class IndexModel : PageModel
{
    private readonly ICaseService cases;

    public IndexModel(ICaseService cases)
    {
        this.cases = cases;
    }

    public IReadOnlyList<DisciplinaryCase> Cases { get; private set; } = Array.Empty<DisciplinaryCase>();

    public async Task OnGetAsync()
    {
        Cases = await cases.ListAllAsync();
    }

    public async Task<IActionResult> OnPostCloseAsync(Guid id)
    {
        await cases.CloseAsync(id);
        return RedirectToPage();
    }
}

