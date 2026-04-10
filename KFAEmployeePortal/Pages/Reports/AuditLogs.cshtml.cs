using KFAEmployeePortal.Application.Authorization;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Auditing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Pages.Reports;

[Authorize(Policy = PolicyNames.CanViewAuditLogs)]
public sealed class AuditLogsModel : PageModel
{
    private readonly IAppDbContext db;

    public AuditLogsModel(IAppDbContext db)
    {
        this.db = db;
    }

    public IReadOnlyList<AuditLogEntry> Items { get; private set; } = Array.Empty<AuditLogEntry>();

    public async Task OnGetAsync()
    {
        Items = await db.AuditLogs
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(200)
            .ToListAsync();
    }
}

