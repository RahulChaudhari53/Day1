using System.Text.Json;

namespace TaskManager;

public class TaskRepository
{
    private readonly string filePath = "tasks.json";

    public void Save(List<Task> tasks)
    {
        string json = JsonSerializer.Serialize(tasks);
        File.WriteAllText(filePath, json);
    }

    public List<Task> Load()
    {
        if (!File.Exists(filePath))
        {
            return new List<Task>();
        }

        string json = File.ReadAllText(filePath);

        List<Task>? tasks = JsonSerializer.Deserialize<List<Task>>(json);

        return tasks ?? new List<Task>();
    }

}