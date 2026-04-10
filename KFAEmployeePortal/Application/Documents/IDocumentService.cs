using KFAEmployeePortal.Domain.Documents;

namespace KFAEmployeePortal.Application.Documents;

public interface IDocumentService
{
    Task<IReadOnlyList<DocumentRecord>> ListForEmployeeAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<DocumentRecord> UploadAsync(DocumentUploadRequest request, CancellationToken cancellationToken = default);
    Task<(DocumentRecord Record, Stream Content)> DownloadAsync(Guid documentId, CancellationToken cancellationToken = default);
}

