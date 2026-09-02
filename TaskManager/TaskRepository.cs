using System.Text.Json;

namespace TaskManager;

public class TaskRepository
{
    private readonly string filePath = "C:\\Users\\rchaudhari\\Downloads\\train_dotnet\\TaskManager\\TaskManager\\tasks.json";

    public void Save(List<TaskItem> tasks)
    {
        string json = JsonSerializer.Serialize(tasks);
        File.WriteAllText(filePath, json);
    }

    public List<TaskItem> Load()
    {
        if (!File.Exists(filePath))
        {
            return new List<TaskItem>();
        }

        string json = File.ReadAllText(filePath);

        List<TaskItem>? tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);

        return tasks ?? new List<TaskItem>();
    }
}