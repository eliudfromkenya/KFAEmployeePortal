using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Attendance;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Attendance;

public sealed class SubmitModel : PageModel
{
    private readonly IAttendanceService attendance;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;

    public SubmitModel(IAttendanceService attendance, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.attendance = attendance;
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

        await attendance.SubmitAsync(
            new AttendanceSubmitRequest(
                EmployeeId: Input.EmployeeId,
                WorkDate: DateOnly.FromDateTime(Input.WorkDate),
                ShiftCode: Input.ShiftCode,
                ExceptionReason: Input.ExceptionReason,
                RequesterUserId: userId,
                RequesterUserName: userName
            )
        );

        return RedirectToPage("/Workflows/Attendance/Index");
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public DateTime WorkDate { get; set; } = DateTime.Today;

        [Required]
        [MaxLength(32)]
        public string ShiftCode { get; set; } = "DAY";

        [MaxLength(500)]
        public string? ExceptionReason { get; set; }
    }
}

