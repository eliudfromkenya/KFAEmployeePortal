namespace KFAEmployeePortal.Domain.Common;

public abstract class BaseEntity
{
    protected BaseEntity()
    {
    }

    protected BaseEntity(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; protected set; }
    public DateTime CreatedAtUtc { get; private set; }
    public string? CreatedBy { get; private set; }
    public DateTime? LastModifiedAtUtc { get; private set; }
    public string? LastModifiedBy { get; private set; }
    public bool IsDeleted { get; private set; }

    public void MarkCreated(DateTime nowUtc, string? createdBy)
    {
        CreatedAtUtc = nowUtc;
        CreatedBy = createdBy;
    }

    public void MarkModified(DateTime nowUtc, string? modifiedBy)
    {
        LastModifiedAtUtc = nowUtc;
        LastModifiedBy = modifiedBy;
    }

    public void SoftDelete(DateTime nowUtc, string? deletedBy)
    {
        IsDeleted = true;
        LastModifiedAtUtc = nowUtc;
        LastModifiedBy = deletedBy;
    }
}
