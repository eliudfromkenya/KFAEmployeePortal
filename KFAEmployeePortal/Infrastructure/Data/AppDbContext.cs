using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Auditing;
using KFAEmployeePortal.Domain.Announcements;
using KFAEmployeePortal.Domain.Attendance;
using KFAEmployeePortal.Domain.Cases;
using KFAEmployeePortal.Domain.Common;
using KFAEmployeePortal.Domain.Contracts;
using KFAEmployeePortal.Domain.Documents;
using KFAEmployeePortal.Domain.Employees;
using KFAEmployeePortal.Domain.Exit;
using KFAEmployeePortal.Domain.Leave;
using KFAEmployeePortal.Domain.Organization;
using KFAEmployeePortal.Domain.Tasks;
using KFAEmployeePortal.Domain.Training;
using KFAEmployeePortal.Domain.Transfers;
using KFAEmployeePortal.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Infrastructure.Data;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    private readonly ICurrentUserService currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService currentUser) : base(options)
    {
        this.currentUser = currentUser;
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveApplication> LeaveApplications => Set<LeaveApplication>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<DocumentRecord> DocumentRecords => Set<DocumentRecord>();
    public DbSet<OrganizationUnit> OrganizationUnits => Set<OrganizationUnit>();
    public DbSet<AuditLogEntry> AuditLogs => Set<AuditLogEntry>();

    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<EmploymentContract> EmploymentContracts => Set<EmploymentContract>();
    public DbSet<TrainingRequest> TrainingRequests => Set<TrainingRequest>();
    public DbSet<TransferRequest> TransferRequests => Set<TransferRequest>();
    public DbSet<ExitRequest> ExitRequests => Set<ExitRequest>();
    public DbSet<DisciplinaryCase> DisciplinaryCases => Set<DisciplinaryCase>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Employee>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.PayrollNo).IsUnique();
            b.Property(x => x.PayrollNo).HasMaxLength(64).IsRequired();
            b.Property(x => x.FullName).HasMaxLength(256).IsRequired();
            b.Property(x => x.Email).HasMaxLength(256);
            b.Property(x => x.Phone).HasMaxLength(64);
            b.Property(x => x.NationalId).HasMaxLength(64);
            b.Property(x => x.KraPin).HasMaxLength(64);
            b.Property(x => x.NssfNo).HasMaxLength(64);
            b.Property(x => x.NhifNo).HasMaxLength(64);
        });

        builder.Entity<LeaveType>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.Name).IsUnique();
            b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        builder.Entity<LeaveApplication>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.RequesterUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.RequesterUserName).HasMaxLength(256).IsRequired();
            b.Property(x => x.LeaveTypeName).HasMaxLength(100).IsRequired();
            b.Property(x => x.RejectionReason).HasMaxLength(500);
        });

        builder.Entity<DocumentRecord>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Category).HasMaxLength(64).IsRequired();
            b.Property(x => x.ConfidentialityLevel).HasMaxLength(64).IsRequired();
            b.Property(x => x.OriginalFileName).HasMaxLength(255).IsRequired();
            b.Property(x => x.StoragePath).HasMaxLength(1024).IsRequired();
        });

        builder.Entity<OrganizationUnit>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.Type, x.Name }).IsUnique();
            b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        });

        builder.Entity<AuditLogEntry>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.CreatedAtUtc);
            b.Property(x => x.Action).HasMaxLength(80).IsRequired();
            b.Property(x => x.EntityType).HasMaxLength(120).IsRequired();
            b.Property(x => x.EntityId).HasMaxLength(80);
            b.Property(x => x.Summary).HasMaxLength(1000);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.UserName).HasMaxLength(256);
        });

        builder.Entity<Announcement>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.PublishedAtUtc);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Body).HasMaxLength(4000).IsRequired();
            b.Property(x => x.AudienceRole).HasMaxLength(64);
        });

        builder.Entity<TaskItem>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.OwnerUserId);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(2000);
            b.Property(x => x.OwnerUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.OwnerUserName).HasMaxLength(256).IsRequired();
        });

        builder.Entity<AttendanceRecord>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.EmployeeId);
            b.Property(x => x.ShiftCode).HasMaxLength(32).IsRequired();
            b.Property(x => x.ExceptionReason).HasMaxLength(500);
            b.Property(x => x.RequesterUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.RequesterUserName).HasMaxLength(256).IsRequired();
            b.Property(x => x.RejectionReason).HasMaxLength(500);
        });

        builder.Entity<EmploymentContract>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.EmployeeId);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Notes).HasMaxLength(1000);
        });

        builder.Entity<TrainingRequest>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.EmployeeId);
            b.Property(x => x.CourseName).HasMaxLength(200).IsRequired();
            b.Property(x => x.RequesterUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.RequesterUserName).HasMaxLength(256).IsRequired();
            b.Property(x => x.RejectionReason).HasMaxLength(500);
        });

        builder.Entity<TransferRequest>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.EmployeeId);
            b.Property(x => x.Notes).HasMaxLength(1000);
            b.Property(x => x.RequesterUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.RequesterUserName).HasMaxLength(256).IsRequired();
            b.Property(x => x.RejectionReason).HasMaxLength(500);
        });

        builder.Entity<ExitRequest>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.EmployeeId);
            b.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
            b.Property(x => x.RequesterUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.RequesterUserName).HasMaxLength(256).IsRequired();
            b.Property(x => x.RejectionReason).HasMaxLength(500);
        });

        builder.Entity<DisciplinaryCase>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.EmployeeId);
            b.Property(x => x.CaseType).HasMaxLength(100).IsRequired();
            b.Property(x => x.Summary).HasMaxLength(2000).IsRequired();
            b.Property(x => x.ConfidentialityLevel).HasMaxLength(64).IsRequired();
            b.Property(x => x.OpenedByUserId).HasMaxLength(128).IsRequired();
            b.Property(x => x.OpenedByUserName).HasMaxLength(256).IsRequired();
        });

        builder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<DocumentRecord>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<LeaveApplication>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<OrganizationUnit>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Announcement>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<TaskItem>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<AttendanceRecord>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<EmploymentContract>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<TrainingRequest>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<TransferRequest>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<ExitRequest>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<DisciplinaryCase>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var actor = currentUser.GetUserName() ?? currentUser.GetUserId();

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.MarkCreated(now, actor);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.MarkModified(now, actor);
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
