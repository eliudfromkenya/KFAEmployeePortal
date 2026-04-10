using KFAEmployeePortal.Application.Auditing;
using KFAEmployeePortal.Application.Common;
using KFAEmployeePortal.Application.Data;
using KFAEmployeePortal.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace KFAEmployeePortal.Application.Documents;

public sealed class DocumentService : IDocumentService
{
    private readonly IAppDbContext db;
    private readonly IFileStorage fileStorage;
    private readonly IAuditLogger audit;
    private readonly ICurrentUserService currentUser;

    public DocumentService(IAppDbContext db, IFileStorage fileStorage, IAuditLogger audit, ICurrentUserService currentUser)
    {
        this.db = db;
        this.fileStorage = fileStorage;
        this.audit = audit;
        this.currentUser = currentUser;
    }

    public async Task<IReadOnlyList<DocumentRecord>> ListForEmployeeAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await db.DocumentRecords
            .Where(d => d.EmployeeId == employeeId)
            .OrderByDescending(d => d.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<DocumentRecord> UploadAsync(DocumentUploadRequest request, CancellationToken cancellationToken = default)
    {
        var storagePath = await fileStorage.SaveAsync(request.Content, request.FileName, cancellationToken);

        var record = new DocumentRecord(
            id: Guid.NewGuid(),
            employeeId: request.EmployeeId,
            category: request.Category,
            confidentialityLevel: request.ConfidentialityLevel,
            originalFileName: request.FileName,
            storagePath: storagePath,
            version: 1
        );

        db.DocumentRecords.Add(record);
        await db.SaveChangesAsync(cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "DocumentUploaded",
                EntityType: nameof(DocumentRecord),
                EntityId: record.Id.ToString(),
                Summary: $"Uploaded {record.OriginalFileName} for employee {record.EmployeeId}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return record;
    }

    public async Task<(DocumentRecord Record, Stream Content)> DownloadAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var record = await db.DocumentRecords.FirstAsync(d => d.Id == documentId, cancellationToken);
        var stream = await fileStorage.OpenReadAsync(record.StoragePath, cancellationToken);

        await audit.LogAsync(
            new AuditLogRequest(
                Action: "DocumentDownloaded",
                EntityType: nameof(DocumentRecord),
                EntityId: record.Id.ToString(),
                Summary: $"Downloaded {record.OriginalFileName}",
                UserId: currentUser.GetUserId(),
                UserName: currentUser.GetUserName()
            ),
            cancellationToken
        );

        return (record, stream);
    }
}

