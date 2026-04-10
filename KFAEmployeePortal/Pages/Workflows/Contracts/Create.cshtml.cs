using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Contracts;
using KFAEmployeePortal.Application.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Contracts;

[Authorize(Policy = PolicyNames.CanManageContracts)]
public sealed class CreateModel : PageModel
{
    private readonly IContractService contracts;
    private readonly IAppDbContext db;

    public CreateModel(IContractService contracts, IAppDbContext db)
    {
        this.contracts = contracts;
        this.db = db;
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

        await contracts.CreateAsync(
            new ContractCreateRequest(
                EmployeeId: Input.EmployeeId,
                Title: Input.Title,
                StartDate: DateOnly.FromDateTime(Input.StartDate),
                EndDate: DateOnly.FromDateTime(Input.EndDate),
                Notes: Input.Notes
            )
        );

        return RedirectToPage("/Workflows/Contracts/Index");
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = "Employment Contract";

        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}

