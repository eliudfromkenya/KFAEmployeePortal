using KFAEmployeePortal.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Reports;

[Authorize(Policy = PolicyNames.CanViewReports)]
public sealed class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}

