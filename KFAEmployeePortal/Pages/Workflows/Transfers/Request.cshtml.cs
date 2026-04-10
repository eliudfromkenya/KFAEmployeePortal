using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Transfers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Transfers;

public sealed class RequestModel : PageModel
{
    private readonly ITransferService transfers;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;

    public RequestModel(ITransferService transfers, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.transfers = transfers;
        this.db = db;
        this.currentUser = currentUser;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<SelectListItem> EmployeeOptions { get; private set; } = new();
    public List<SelectListItem> OrganizationOptions { get; private set; } = new();

    public async Task OnGetAsync()
    {
        EmployeeOptions = await db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new SelectListItem($"{e.FullName} ({e.PayrollNo})", e.Id.ToString()))
            .ToListAsync();

        OrganizationOptions = await db.OrganizationUnits
            .OrderBy(o => o.Type)
            .ThenBy(o => o.Name)
            .Select(o => new SelectListItem($"{o.Type}: {o.Name}", o.Id.ToString()))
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

        await transfers.RequestAsync(
            new TransferCreateRequest(
                EmployeeId: Input.EmployeeId,
                FromOrganizationUnitId: Input.FromOrganizationUnitId,
                ToOrganizationUnitId: Input.ToOrganizationUnitId,
                EffectiveDate: DateOnly.FromDateTime(Input.EffectiveDate),
                Notes: Input.Notes,
                RequesterUserId: userId,
                RequesterUserName: userName
            )
        );

        return RedirectToPage("/Workflows/Transfers/Index");
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        public Guid? FromOrganizationUnitId { get; set; }
        public Guid? ToOrganizationUnitId { get; set; }

        [Required]
        public DateTime EffectiveDate { get; set; } = DateTime.Today;

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}

