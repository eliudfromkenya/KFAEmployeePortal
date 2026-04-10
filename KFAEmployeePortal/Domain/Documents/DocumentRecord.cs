using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Documents;

public sealed class DocumentRecord : BaseEntity
{
    private DocumentRecord() : base()
    {
        Category = string.Empty;
        ConfidentialityLevel = string.Empty;
        OriginalFileName = string.Empty;
        StoragePath = string.Empty;
    }

    public DocumentRecord(
        Guid id,
        Guid employeeId,
        string category,
        string confidentialityLevel,
        string originalFileName,
        string storagePath,
        int version
    ) : base(id)
    {
        EmployeeId = employeeId;
        Category = category;
        ConfidentialityLevel = confidentialityLevel;
        OriginalFileName = originalFileName;
        StoragePath = storagePath;
        Version = version;
    }

    public Guid EmployeeId { get; private set; }
    public string Category { get; private set; }
    public string ConfidentialityLevel { get; private set; }
    public string OriginalFileName { get; private set; }
    public string StoragePath { get; private set; }
    public int Version { get; private set; }
}
