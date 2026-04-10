using KFAEmployeePortal.Domain.Auditing;
using KFAEmployeePortal.Domain.Documents;
using KFAEmployeePortal.Domain.Employees;
using KFAEmployeePortal.Domain.Leave;
using KFAEmployeePortal.Domain.Organization;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Data;

public interface IAppDbContext
{
    DbSet<Employee> Employees { get; }
    DbSet<LeaveApplication> LeaveApplications { get; }
    DbSet<LeaveType> LeaveTypes { get; }
    DbSet<DocumentRecord> DocumentRecords { get; }
    DbSet<OrganizationUnit> OrganizationUnits { get; }
    DbSet<AuditLogEntry> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

