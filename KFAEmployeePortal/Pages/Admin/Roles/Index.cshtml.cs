using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Admin.Roles;

[Authorize(Policy = PolicyNames.CanAdminister)]
public sealed class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> users;

    public IndexModel(UserManager<ApplicationUser> users)
    {
        this.users = users;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<string> AllRoles { get; private set; } = Array.Empty<string>();

    public void OnGet()
    {
        AllRoles = RoleNames.All;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        OnGet();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await users.FindByNameAsync(Input.UserName);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "User not found.");
            return Page();
        }

        if (!RoleNames.All.Contains(Input.Role))
        {
            ModelState.AddModelError(string.Empty, "Invalid role.");
            return Page();
        }

        var result = await users.AddToRoleAsync(user, Input.Role);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Failed to assign role.");
            return Page();
        }

        return RedirectToPage();
    }

    public sealed class InputModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = RoleNames.Employee;
    }
}

