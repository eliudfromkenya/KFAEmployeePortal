using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Training;

public sealed class TrainingRequest : BaseEntity
{
    private TrainingRequest() : base()
    {
        CourseName = string.Empty;
        Status = TrainingStatus.Submitted;
        RequesterUserId = string.Empty;
        RequesterUserName = string.Empty;
    }

    public TrainingRequest(Guid id, Guid employeeId, string courseName, DateOnly startDate, DateOnly endDate, decimal? budgetAmount, string requesterUserId, string requesterUserName) : base(id)
    {
        EmployeeId = employeeId;
        CourseName = courseName;
        StartDate = startDate;
        EndDate = endDate;
        BudgetAmount = budgetAmount;
        RequesterUserId = requesterUserId;
        RequesterUserName = requesterUserName;
        Status = TrainingStatus.Submitted;
    }

    public Guid EmployeeId { get; private set; }
    public string CourseName { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal? BudgetAmount { get; private set; }
    public string RequesterUserId { get; private set; }
    public string RequesterUserName { get; private set; }
    public TrainingStatus Status { get; private set; }
    public string? ApprovedByUserId { get; private set; }
    public string? ApprovedByUserName { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public string? RejectedByUserId { get; private set; }
    public string? RejectedByUserName { get; private set; }
    public DateTime? RejectedAtUtc { get; private set; }
    public string? RejectionReason { get; private set; }

    public void Approve(string userId, string userName)
    {
        if (Status != TrainingStatus.Submitted)
        {
            throw new InvalidOperationException("Training request is not awaiting approval.");
        }

        Status = TrainingStatus.Approved;
        ApprovedByUserId = userId;
        ApprovedByUserName = userName;
        ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string userId, string userName, string reason)
    {
        if (Status != TrainingStatus.Submitted)
        {
            throw new InvalidOperationException("Training request is not awaiting approval.");
        }

        Status = TrainingStatus.Rejected;
        RejectedByUserId = userId;
        RejectedByUserName = userName;
        RejectedAtUtc = DateTime.UtcNow;
        RejectionReason = reason;
    }
}

