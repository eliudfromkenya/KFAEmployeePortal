using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Attendance;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Attendance;

public sealed class AttendanceService : IAttendanceService
{
    private readonly IAppDbContext db;
    private readonly IAuditLogger audit;

    public AttendanceService(IAppDbContext db, IAuditLogger audit)
    {
        this.db = db;
        this.audit = audit;
    }

    public async Task<IReadOnlyList<AttendanceRecord>> ListMineAsync(string requesterUserId, CancellationToken cancellationToken = default)
    {
        return await db.AttendanceRecords
            .Where(a => a.RequesterUserId == requesterUserId)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AttendanceRecord>> ListPendingAsync(CancellationToken cancellationToken = default)
    {
        return await db.AttendanceRecords
            .Where(a => a.Status == AttendanceStatus.Submitted)
            .OrderBy(a => a.WorkDate)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<AttendanceRecord> SubmitAsync(AttendanceSubmitRequest request, CancellationToken cancellationToken = default)
    {
        var record = new AttendanceRecord(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            workDate: request.WorkDate,
            shiftCode: request.ShiftCode.Trim(),
            exceptionReason: request.ExceptionReason?.Trim(),
            requesterUserId: request.RequesterUserId,
            requesterUserName: request.RequesterUserName
        );

        db.AttendanceRecords.Add(record);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "AttendanceSubmitted",
                EntityType: nameof(AttendanceRecord),
                EntityId: record.Id.ToString(),
                Summary: $"Attendance submitted {record.WorkDate} shift {record.ShiftCode}",
                UserId: request.RequesterUserId,
                UserName: request.RequesterUserName
            ),
            cancellationToken
        );

        return record;
    }

    public async Task ApproveAsync(Guid id, string approverUserId, string approverUserName, CancellationToken cancellationToken = default)
    {
        var record = await db.AttendanceRecords.FirstAsync(a => a.Id == id, cancellationToken);
        record.Approve(approverUserId, approverUserName);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "AttendanceApproved",
                EntityType: nameof(AttendanceRecord),
                EntityId: record.Id.ToString(),
                Summary: $"Attendance approved {record.WorkDate} shift {record.ShiftCode}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }

    public async Task RejectAsync(Guid id, string approverUserId, string approverUserName, string reason, CancellationToken cancellationToken = default)
    {
        var record = await db.AttendanceRecords.FirstAsync(a => a.Id == id, cancellationToken);
        record.Reject(approverUserId, approverUserName, reason);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "AttendanceRejected",
                EntityType: nameof(AttendanceRecord),
                EntityId: record.Id.ToString(),
                Summary: $"Attendance rejected: {reason}",
                UserId: approverUserId,
                UserName: approverUserName
            ),
            cancellationToken
        );
    }
}

