using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Application.Documents;
using KFAEmployeePortal.Domain.Documents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Documents;

public sealed class IndexModel : PageModel
{
    private readonly IAppDbContext db;
    private readonly IDocumentService documents;

    public IndexModel(IAppDbContext db, IDocumentService documents)
    {
        this.db = db;
        this.documents = documents;
    }

    [BindProperty(SupportsGet = true)]
    public Guid EmployeeId { get; set; }

    public List<SelectListItem> EmployeeOptions { get; private set; } = new();
    public IReadOnlyList<DocumentRecord> Documents { get; private set; } = Array.Empty<DocumentRecord>();

    public async Task OnGetAsync()
    {
        EmployeeOptions = await db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new SelectListItem($"{e.FullName} ({e.PayrollNo})", e.Id.ToString()))
            .ToListAsync();

        if (EmployeeId != Guid.Empty)
        {
            Documents = await documents.ListForEmployeeAsync(EmployeeId);
        }
    }
}

