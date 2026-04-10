using KFAEmployeePortal.Domain.Auditing;
using KFAEmployeePortal.Domain.Announcements;
using KFAEmployeePortal.Domain.Attendance;
using KFAEmployeePortal.Domain.Cases;
using KFAEmployeePortal.Domain.Contracts;
using KFAEmployeePortal.Domain.Documents;
using KFAEmployeePortal.Domain.Employees;
using KFAEmployeePortal.Domain.Exit;
using KFAEmployeePortal.Domain.Leave;
using KFAEmployeePortal.Domain.Organization;
using KFAEmployeePortal.Domain.Tasks;
using KFAEmployeePortal.Domain.Training;
using KFAEmployeePortal.Domain.Transfers;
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

    DbSet<Announcement> Announcements { get; }
    DbSet<TaskItem> Tasks { get; }
    DbSet<AttendanceRecord> AttendanceRecords { get; }
    DbSet<EmploymentContract> EmploymentContracts { get; }
    DbSet<TrainingRequest> TrainingRequests { get; }
    DbSet<TransferRequest> TransferRequests { get; }
    DbSet<ExitRequest> ExitRequests { get; }
    DbSet<DisciplinaryCase> DisciplinaryCases { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

