using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Contracts;

public sealed class ContractService : IContractService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;
    private readonly ICurrentUserService currentUser;

    public ContractService(IAppDbContext db, IAuditLogger audit, ICurrentUserService currentUser)
    {
        this.db = db;
        this.audit = audit;
        this.currentUser = currentUser;
    }

    public async Task<IReadOnlyList<EmploymentContract>> ListAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.EmploymentContracts
            .OrderByDescending(c => c.EndDate)
            .Take(500)
            .ToListAsync(cancellationToken);
    }

    public async Task<EmploymentContract> CreateAsync(ContractCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.EndDate < request.StartDate)
        {
            throw new InvalidOperationException("Contract end date cannot be before start date.");
        }

        var contract = new EmploymentContract(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            title: request.Title.Trim(),
            startDate: request.StartDate,
            endDate: request.EndDate,
            notes: request.Notes?.Trim()
        );

        db.EmploymentContracts.Add(contract);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "ContractCreated",
                EntityType: nameof(EmploymentContract),
                EntityId: contract.Id.ToString(),
                Summary: $"Created contract {contract.Title} {contract.StartDate}..{contract.EndDate}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return contract;
    }
}

