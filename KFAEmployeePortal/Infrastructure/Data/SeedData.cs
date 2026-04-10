using KFAEmployeePortal.Infrastructure.Identity;
using KFAEmployeePortal.Domain.Leave;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in RoleNames.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, Options.AdminBootstrapOptions options)
    {
        if (!options.Enabled)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(options.InitialPassword))
        {
            return;
        }

        var existing = await userManager.FindByNameAsync(options.UserName);
        if (existing != null)
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = options.UserName,
            Email = null,
            EmailConfirmed = true
        };

        var created = await userManager.CreateAsync(admin, options.InitialPassword);
        if (!created.Succeeded)
        {
            return;
        }

        foreach (var role in options.Roles)
        {
            if (RoleNames.All.Contains(role))
            {
                await userManager.AddToRoleAsync(admin, role);
            }
        }
    }

    public static async Task SeedReferenceDataAsync(AppDbContext db)
    {
        if (!await db.LeaveTypes.AnyAsync())
        {
            db.LeaveTypes.Add(new LeaveType(Guid.NewGuid(), "Annual Leave", 21));
            db.LeaveTypes.Add(new LeaveType(Guid.NewGuid(), "Sick Leave", 14));
            db.LeaveTypes.Add(new LeaveType(Guid.NewGuid(), "Maternity Leave", 90));
            db.LeaveTypes.Add(new LeaveType(Guid.NewGuid(), "Paternity Leave", 14));
            await db.SaveChangesAsync();
        }
    }
}

