using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Exit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Exit;

public sealed class RequestModel : PageModel
{
    private readonly IExitService exits;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;

    public RequestModel(IExitService exits, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.exits = exits;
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

        await exits.RequestAsync(
            new ExitCreateRequest(
                EmployeeId: Input.EmployeeId,
                LastWorkingDate: DateOnly.FromDateTime(Input.LastWorkingDate),
                Reason: Input.Reason,
                RequesterUserId: userId,
                RequesterUserName: userName
            )
        );

        return RedirectToPage("/Workflows/Exit/Index");
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public DateTime LastWorkingDate { get; set; } = DateTime.Today;

        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;
    }
}

