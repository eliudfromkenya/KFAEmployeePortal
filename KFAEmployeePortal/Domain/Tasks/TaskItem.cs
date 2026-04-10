using KFAEmployeePortal.Domain.Common;

namespace KFAEmployeePortal.Domain.Tasks;

public sealed class TaskItem : BaseEntity
{
    private TaskItem() : base()
    {
        Title = string.Empty;
        Status = TaskItemStatus.Open;
        OwnerUserId = string.Empty;
        OwnerUserName = string.Empty;
    }

    public TaskItem(Guid id, string title, string? description, DateOnly? dueDate, string ownerUserId, string ownerUserName) : base(id)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
        OwnerUserId = ownerUserId;
        OwnerUserName = ownerUserName;
        Status = TaskItemStatus.Open;
    }

    public string Title { get; private set; }
    public string? Description { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public string OwnerUserId { get; private set; }
    public string OwnerUserName { get; private set; }
    public TaskItemStatus Status { get; private set; }

    public void MarkInProgress()
    {
        Status = TaskItemStatus.InProgress;
    }

    public void MarkDone()
    {
        Status = TaskItemStatus.Done;
    }
}
