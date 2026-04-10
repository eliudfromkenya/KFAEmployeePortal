namespace KFAEmployeePortal.Application.Training;

public sealed record TrainingCreateRequest(
    Guid EmployeeId,
    string CourseName,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal? BudgetAmount,
    string RequesterUserId,
    string RequesterUserName
);

