using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Employees;

[Authorize(Policy = PolicyNames.CanManageEmployees)]
public sealed class CreateModel : PageModel
{
    private readonly IEmployeeService employees;

    public CreateModel(IEmployeeService employees)
    {
        this.employees = employees;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var created = await employees.CreateAsync(
            new EmployeeCreateRequest(
                PayrollNo: Input.PayrollNo,
                FullName: Input.FullName,
                NationalId: Input.NationalId,
                KraPin: Input.KraPin,
                NssfNo: Input.NssfNo,
                NhifNo: Input.NhifNo,
                Email: Input.Email,
                Phone: Input.Phone,
                OrganizationUnitId: null,
                EmploymentType: Input.EmploymentType
            )
        );

        return RedirectToPage("/Employees/Details", new { id = created.Id });
    }

    public sealed class InputModel
    {
        [Required]
        [MaxLength(64)]
        public string PayrollNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string FullName { get; set; } = string.Empty;

        public string? NationalId { get; set; }
        public string? KraPin { get; set; }
        public string? NssfNo { get; set; }
        public string? NhifNo { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        [Required]
        public string EmploymentType { get; set; } = "Permanent";
    }
}

