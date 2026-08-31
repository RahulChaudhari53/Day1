namespace TaskManager;

public abstract class Entity
{
    private static int nextId = 1;
    public int Id { get; private set; }
    protected Entity()
    {
        Id = nextId;
        nextId++;
    }

    public static void SetNextId(int id)
    {
        if (id >= nextId)
        {
            nextId = id + 1;
        }
    }

    public void SetId(int id)
    {
        Id = id;
        SetNextId(id);
    }
}