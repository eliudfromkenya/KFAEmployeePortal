using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Leave;

public sealed class LeaveType : BaseEntity
{
    private LeaveType() : base()
    {
        Name = string.Empty;
    }

    public LeaveType(Guid id, string name, int defaultDaysPerYear) : base(id)
    {
        Name = name;
        DefaultDaysPerYear = defaultDaysPerYear;
    }

    public string Name { get; private set; }
    public int DefaultDaysPerYear { get; private set; }
}

