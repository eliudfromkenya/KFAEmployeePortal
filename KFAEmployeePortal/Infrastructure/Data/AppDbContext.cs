using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Auditing;
using KFAEmployeePortal.Domain.Common;
using KFAEmployeePortal.Domain.Documents;
using KFAEmployeePortal.Domain.Employees;
using KFAEmployeePortal.Domain.Leave;
using KFAEmployeePortal.Domain.Organization;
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
            b.Property(x => x.KRAPin).HasMaxLength(64);
            b.Property(x => x.NSSFNo).HasMaxLength(64);
            b.Property(x => x.NHIFNo).HasMaxLength(64);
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

        builder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<DocumentRecord>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<LeaveApplication>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<OrganizationUnit>().HasQueryFilter(e => !e.IsDeleted);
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

