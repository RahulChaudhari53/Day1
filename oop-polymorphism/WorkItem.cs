// WorkItem.cs
public class WorkItem : IComparable<WorkItem>
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Priority { get; set; }

    public WorkItem(int id, string title, int priority)
    {
        Id = id;
        Title = title;
        Priority = priority;
    }

    public int CompareTo(WorkItem other)
    {
        if (other == null)
            return 1;

        if (Priority > other.Priority)
            return -1;

        if (Priority < other.Priority)
            return 1;

        return 0;
    }
}
