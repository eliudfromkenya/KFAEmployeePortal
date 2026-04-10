using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Training;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Workflows.Training;

public sealed class RequestModel : PageModel
{
    private readonly ITrainingService training;
    private readonly IAppDbContext db;
    private readonly ICurrentUserService currentUser;

    public RequestModel(ITrainingService training, IAppDbContext db, ICurrentUserService currentUser)
    {
        this.training = training;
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

        await training.RequestAsync(
            new TrainingCreateRequest(
                EmployeeId: Input.EmployeeId,
                CourseName: Input.CourseName,
                StartDate: DateOnly.FromDateTime(Input.StartDate),
                EndDate: DateOnly.FromDateTime(Input.EndDate),
                BudgetAmount: Input.BudgetAmount,
                RequesterUserId: userId,
                RequesterUserName: userName
            )
        );

        return RedirectToPage("/Workflows/Training/Index");
    }

    public sealed class InputModel
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        public DateTime EndDate { get; set; } = DateTime.Today;

        public decimal? BudgetAmount { get; set; }
    }
}

