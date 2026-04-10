namespace KFAEmployeePortal.Application.Authorization;

public static class PolicyNames
{
    public const string CanViewEmployees = "CanViewEmployees";
    public const string CanManageEmployees = "CanManageEmployees";
    public const string CanApproveLeaveAsSupervisor = "CanApproveLeaveAsSupervisor";
    public const string CanApproveLeaveAsHr = "CanApproveLeaveAsHr";
    public const string CanManageDocuments = "CanManageDocuments";
    public const string CanViewAuditLogs = "CanViewAuditLogs";
    public const string CanAdminister = "CanAdminister";
}

