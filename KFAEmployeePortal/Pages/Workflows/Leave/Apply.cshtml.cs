using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Leave;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Leave;

public sealed class ApplyModel : PageModel
{
    private readonly ILeaveService leave;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;

    public ApplyModel(ILeaveService leave, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.leave = leave;
        this.db = db;
        this.currentUser = currentUser;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<SelectListItem> LeaveTypes { get; private set; } = new();
    public List<SelectListItem> EmployeeOptions { get; private set; } = new();

    public async Task OnGetAsync()
    {
        EmployeeOptions = await db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new SelectListItem($"{e.FullName} ({e.PayrollNo})", e.Id.ToString()))
            .ToListAsync();

        LeaveTypes = await db.LeaveTypes
            .OrderBy(t => t.Name)
            .Select(t => new SelectListItem(t.Name, t.Id.ToString()))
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

        var app = await leave.ApplyAsync(
            new LeaveApplyRequest(
                EmployeeId: Input.EmployeeId,
                RequesterUserId: userId,
                RequesterUserName: userName,
                LeaveTypeId: Input.LeaveTypeId,
                StartDate: DateOnly.FromDateTime(Input.StartDate),
                EndDate: DateOnly.FromDateTime(Input.EndDate),
                Notes: Input.Notes
            )
        );

        return RedirectToPage("/Workflows/Leave/Details", new { id = app.Id });
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; } = Guid.Empty;

        [Required]
        public Guid LeaveTypeId { get; set; }

        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        public DateTime EndDate { get; set; } = DateTime.Today;

        public string? Notes { get; set; }
    }
}

