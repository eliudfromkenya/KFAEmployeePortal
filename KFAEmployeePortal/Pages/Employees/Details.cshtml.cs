using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Employees;
using KFAEmployeePortal.Domain.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Employees;

[Authorize(Policy = PolicyNames.CanViewEmployees)]
public sealed class DetailsModel : PageModel
{
    private readonly IEmployeeService employees;

    public DetailsModel(IEmployeeService employees)
    {
        this.employees = employees;
    }

    public Employee Employee { get; private set; } = null!;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var employee = await employees.GetAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        Employee = employee;
        Input = new InputModel
        {
            FullName = employee.FullName,
            Email = employee.Email,
            Phone = employee.Phone,
            EmploymentType = employee.EmploymentType.ToString()
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        var employee = await employees.GetAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        Employee = employee;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await employees.UpdateAsync(new EmployeeUpdateRequest(id, Input.FullName, Input.Email, Input.Phone, OrganizationUnitId: null, Input.EmploymentType));
        return RedirectToPage(new { id });
    }

    public sealed class InputModel
    {
        [Required]
        [MaxLength(256)]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        [Required]
        public string EmploymentType { get; set; } = "Permanent";
    }
}

