using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Employees;
using KFAEmployeePortal.Domain.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Employees;

[Authorize(Policy = PolicyNames.CanViewEmployees)]
public sealed class IndexModel : PageModel
{
    private readonly IEmployeeService employees;

    public IndexModel(IEmployeeService employees)
    {
        this.employees = employees;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public IReadOnlyList<Employee> Employees { get; private set; } = Array.Empty<Employee>();

    public async Task OnGetAsync()
    {
        Employees = await employees.SearchAsync(new EmployeeSearchQuery(Search, OrganizationUnitId: null, EmploymentType: null));
    }
}

