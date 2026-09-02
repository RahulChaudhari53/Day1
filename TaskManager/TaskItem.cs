namespace TaskManager;

public class TaskItem : Entity
{
    public TaskItemStatus Status { get; private set; }
    public string Description { get; private set; }
    public DateOnly EffectiveDate { get; private set; }

    public TaskItem(TaskItemStatus status, string description, DateOnly effectiveDate)
    {
        Status = status;
        Description = description;
        EffectiveDate = effectiveDate;
    }

    public void Complete()
    {
        Status = TaskItemStatus.Completed;
    }
}