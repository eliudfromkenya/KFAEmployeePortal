using KFAEmployeePortal.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Admin;

[Authorize(Policy = PolicyNames.CanAccessAdminArea)]
public sealed class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
