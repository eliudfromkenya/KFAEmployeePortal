using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Cases;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Cases;

[Authorize(Policy = PolicyNames.CanManageCases)]
public sealed class CreateModel : PageModel
{
    private readonly ICaseService cases;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;

    public CreateModel(ICaseService cases, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.cases = cases;
        this.db = db;
        this.currentUser = currentUser;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<SelectListItem> EmployeeOptions { get; private set; } = new();

    public async Task OnGetAsync()
    {
        EmployeeOptions = await db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new SelectListItem($"{e.FullName} ({e.PayrollNo})", e.Id.ToString()))
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await OnGetAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = currentUser.GetUserId();
        var userName = currentUser.GetUserName();
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userName))
        {
            return Forbid();
        }

        await cases.CreateAsync(
            new CaseCreateRequest(
                EmployeeId: Input.EmployeeId,
                CaseType: Input.CaseType,
                Summary: Input.Summary,
                ConfidentialityLevel: Input.ConfidentialityLevel,
                OpenedByUserId: userId,
                OpenedByUserName: userName
            )
        );

        return RedirectToPage("/Workflows/Cases/Index");
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CaseType { get; set; } = "Disciplinary";

        [Required]
        [MaxLength(64)]
        public string ConfidentialityLevel { get; set; } = "Internal";

        [Required]
        [MaxLength(2000)]
        public string Summary { get; set; } = string.Empty;
    }
}

