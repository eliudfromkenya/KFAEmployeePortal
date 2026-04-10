namespace KFAEmployeePortal.Application.Documents;

public sealed record DocumentUploadRequest(
    Guid EmployeeId,
    string Category,
    string ConfidentialityLevel,
    string FileName,
    Stream Content
);

