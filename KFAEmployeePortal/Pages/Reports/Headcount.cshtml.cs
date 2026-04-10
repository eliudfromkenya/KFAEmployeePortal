using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Reports;

[Authorize(Policy = PolicyNames.CanViewReports)]
public sealed class HeadcountModel : PageModel
{
    private readonly IAppDbContext db;

    public HeadcountModel(IAppDbContext db)
    {
        this.db = db;
    }

    public int Permanent { get; private set; }
    public int Contract { get; private set; }
    public int Casual { get; private set; }

    public async Task OnGetAsync()
    {
        Permanent = await db.Employees.CountAsync(e => e.EmploymentType == EmploymentType.Permanent);
        Contract = await db.Employees.CountAsync(e => e.EmploymentType == EmploymentType.Contract);
        Casual = await db.Employees.CountAsync(e => e.EmploymentType == EmploymentType.Casual);
    }
}

