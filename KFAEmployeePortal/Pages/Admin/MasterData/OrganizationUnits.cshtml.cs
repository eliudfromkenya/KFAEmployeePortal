using System.ComponentModel.DataAnnotations;
using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Organization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Admin.MasterData;

[Authorize(Policy = PolicyNames.CanAdminister)]
public sealed class OrganizationUnitsModel : PageModel
{
    private readonly IAppDbContext db;
    private Dictionary<Guid, string> nameLookup = new();

    public OrganizationUnitsModel(IAppDbContext db)
    {
        this.db = db;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<OrganizationUnit> All { get; private set; } = Array.Empty<OrganizationUnit>();
    public List<SelectListItem> ParentOptions { get; private set; } = new();

    public string ResolveParent(Guid? id)
    {
        if (!id.HasValue) return "-";
        return nameLookup.TryGetValue(id.Value, out var v) ? v : id.Value.ToString();
    }

    public async Task OnGetAsync()
    {
        All = await db.OrganizationUnits.OrderBy(o => o.Type).ThenBy(o => o.Name).Take(500).ToListAsync();
        nameLookup = All.ToDictionary(x => x.Id, x => $"{x.Type}: {x.Name}");
        ParentOptions = All.Select(o => new SelectListItem($"{o.Type}: {o.Name}", o.Id.ToString())).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await OnGetAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var type = Enum.Parse<OrganizationUnitType>(Input.Type, true);
        var org = new OrganizationUnit(Guid.NewGuid(), type, Input.Name.Trim(), Input.ParentId);
        db.OrganizationUnits.Add(org);
        await db.SaveChangesAsync();

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var org = await db.OrganizationUnits.FirstAsync(o => o.Id == id);
        org.SoftDelete(DateTime.UtcNow, User.Identity?.Name);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public sealed class InputModel
    {
        [Required]
        public string Type { get; set; } = "Department";

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public Guid? ParentId { get; set; }
    }
}
