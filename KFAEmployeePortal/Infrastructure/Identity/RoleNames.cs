namespace KFAEmployeePortal.Infrastructure.Identity;

public static class RoleNames
{
    public const string Employee = "Employee";
    public const string Supervisor = "Supervisor";
    public const string HROfficer = "HROfficer";
    public const string HRManager = "HRManager";
    public const string PayrollOfficer = "PayrollOfficer";
    public const string TrainingCoordinator = "TrainingCoordinator";
    public const string Auditor = "Auditor";
    public const string Administrator = "Administrator";
    public const string Executive = "Executive";

    public static readonly IReadOnlyList<string> All =
    [
        Employee,
        Supervisor,
        HROfficer,
        HRManager,
        PayrollOfficer,
        TrainingCoordinator,
        Auditor,
        Administrator,
        Executive
    ];
}

