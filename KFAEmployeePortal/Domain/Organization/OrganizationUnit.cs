using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Organization;

public sealed class OrganizationUnit : BaseEntity
{
    private OrganizationUnit() : base()
    {
        Name = string.Empty;
    }

    public OrganizationUnit(Guid id, OrganizationUnitType type, string name, Guid? parentId) : base(id)
    {
        Type = type;
        Name = name;
        ParentId = parentId;
    }

    public OrganizationUnitType Type { get; private set; }
    public string Name { get; private set; }
    public Guid? ParentId { get; private set; }

    public void Update(OrganizationUnitType type, string name, Guid? parentId)
    {
        Type = type;
        Name = name;
        ParentId = parentId;
    }
}

