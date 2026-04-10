using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Employees;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Employees;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;
    private readonly ICurrentUserService currentUser;

    public EmployeeService(IAppDbContext db, IAuditLogger audit, ICurrentUserService currentUser)
    {
        this.db = db;
        this.audit = audit;
        this.currentUser = currentUser;
    }

    public async Task<IReadOnlyList<Employee>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken = default)
    {
        var q = db.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(e => e.FullName.Contains(s) || e.PayrollNo.Contains(s));
        }

        if (query.OrganizationUnitId.HasValue)
        {
            q = q.Where(e => e.OrganizationUnitId == query.OrganizationUnitId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.EmploymentType) && Enum.TryParse<EmploymentType>(query.EmploymentType, true, out var type))
        {
            q = q.Where(e => e.EmploymentType == type);
        }

        return await q.OrderBy(e => e.FullName).Take(250).ToListAsync(cancellationToken);
    }

    public async Task<Employee?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await db.Employees.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Employee> CreateAsync(EmployeeCreateRequest request, CancellationToken cancellationToken = default)
    {
        var employee = new Employee(
            id: Guid.NewGuid(),
            payrollNo: request.PayrollNo.Trim(),
            fullName: request.FullName.Trim(),
            nationalId: request.NationalId?.Trim(),
            kraPin: request.KRApin?.Trim(),
            nssfNo: request.NSSFNo?.Trim(),
            nhifNo: request.NHIFNo?.Trim(),
            email: request.Email?.Trim(),
            phone: request.Phone?.Trim(),
            organizationUnitId: request.OrganizationUnitId,
            employmentType: Enum.Parse<EmploymentType>(request.EmploymentType, true)
        );

        db.Employees.Add(employee);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "EmployeeCreated",
                EntityType: nameof(Employee),
                EntityId: employee.Id.ToString(),
                Summary: $"Created employee {employee.PayrollNo} ({employee.FullName})",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return employee;
    }

    public async Task<Employee> UpdateAsync(EmployeeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await db.Employees.FirstAsync(e => e.Id == request.Id, cancellationToken);
        employee.UpdateProfile(
            fullName: request.FullName.Trim(),
            email: request.Email?.Trim(),
            phone: request.Phone?.Trim(),
            organizationUnitId: request.OrganizationUnitId,
            employmentType: Enum.Parse<EmploymentType>(request.EmploymentType, true)
        );

        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "EmployeeUpdated",
                EntityType: nameof(Employee),
                EntityId: employee.Id.ToString(),
                Summary: $"Updated employee {employee.PayrollNo} ({employee.FullName})",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return employee;
    }
}

