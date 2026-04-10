using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KFAEmployeePortal.Pages.Account;

[AllowAnonymous]
public sealed class ForgotPasswordModel : PageModel
{
    private readonly UserManager<ApplicationUser> users;

    public ForgotPasswordModel(UserManager<ApplicationUser> users)
    {
        this.users = users;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool Submitted { get; private set; }

    public void OnGet()
    {
        Submitted = false;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Submitted = false;
            return Page();
        }

        var user = await users.FindByNameAsync(Input.UserName);
        if (user != null)
        {
            _ = await users.GeneratePasswordResetTokenAsync(user);
        }

        Submitted = true;
        return Page();
    }

    public sealed class InputModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
    }
}

