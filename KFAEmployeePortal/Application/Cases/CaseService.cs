using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Cases;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Cases;

public sealed class CaseService : ICaseService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;
    private readonly ICurrentUserService currentUser;

    public CaseService(IAppDbContext db, IAuditLogger audit, ICurrentUserService currentUser)
    {
        this.db = db;
        this.audit = audit;
        this.currentUser = currentUser;
    }

    public async Task<IReadOnlyList<DisciplinaryCase>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.DisciplinaryCases
            .OrderByDescending(c => c.CreatedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<DisciplinaryCase> CreateAsync(CaseCreateRequest request, CancellationToken cancellationToken = default)
    {
        var d = new DisciplinaryCase(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            caseType: request.CaseType.Trim(),
            summary: request.Summary.Trim(),
            confidentialityLevel: request.ConfidentialityLevel.Trim(),
            openedByUserId: request.OpenedByUserId,
            openedByUserName: request.OpenedByUserName
        );

        db.DisciplinaryCases.Add(d);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "CaseOpened",
                EntityType: nameof(DisciplinaryCase),
                EntityId: d.Id.ToString(),
                Summary: $"Opened case {d.CaseType} ({d.ConfidentialityLevel})",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return d;
    }

    public async Task CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var d = await db.DisciplinaryCases.FirstAsync(c => c.Id == id, cancellationToken);
        d.Close();
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "CaseClosed",
                EntityType: nameof(DisciplinaryCase),
                EntityId: d.Id.ToString(),
                Summary: $"Closed case {d.CaseType}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );
    }
}

