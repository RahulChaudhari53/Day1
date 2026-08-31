namespace TaskManager;

public class Task : Entity
{
    public TaskStatus Status { get; private set; }
    public string Description { get; private set; }
    public DateOnly EffectiveDate { get; private set; }

    public Task(TaskStatus status, string description, DateOnly effectiveDate)
    {
        Status = status;
        Description = description;
        EffectiveDate = effectiveDate;
    }

    public void Complete()
    {
        Status = TaskStatus.Completed;
    }
}
