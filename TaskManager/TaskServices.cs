namespace TaskManager;

public class TaskServices
{
    private List<TaskItem> tasks = new List<TaskItem>();
    private TaskRepository taskRepository = new TaskRepository();

    public TaskServices()
    {
        tasks = taskRepository.Load();

        if (tasks.Count > 0)
        {
            int maxId = tasks.Max(t => t.Id);
            Entity.SetNextId(maxId);
        }

    }

    public TaskItem? FindById(int id)
    {
        foreach (TaskItem task in tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }

        return null;
    }

    public void AddTask(TaskItem task)
    {
        tasks.Add(task);
        taskRepository.Save(tasks);
        Console.WriteLine($"Task Added with id {task.Id}");
    }

    public void DeleteTask(int id)
    {
        TaskItem? task = FindById(id);

        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        tasks.Remove(task);
        taskRepository.Save(tasks);
        Console.WriteLine("Task Deleted");
    }

    public void CompleteTask(int id)
    {
        TaskItem? task = FindById(id);

        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        task.Complete();
        taskRepository.Save(tasks);
        Console.WriteLine("Task Status: " + task.Status);
    }

    public void ListCurrentTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        bool found = false;

        foreach (TaskItem task in tasks)
        {
            if (task.EffectiveDate <= DateOnly.FromDateTime(DateTime.Today))
            {
                Console.WriteLine(
                    $"{task.Id} - {task.Status} - {task.Description} - {task.EffectiveDate}"
                );

                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No current tasks found.");
        }
    }

    public void ListAllTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        foreach (TaskItem task in tasks)
        {
            Console.WriteLine(
                $"{task.Id} - {task.Status} - {task.Description} - {task.EffectiveDate}"
            );
        }
    }

    public void SearchTask(string searchText)
    {
        bool found = false;

        foreach (TaskItem task in tasks)
        {
            if (task.Status.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                task.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    $"{task.Id} - {task.Status} - {task.Description}"
                );

                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No matching tasks found.");
        }
    }

    public void FilterTasksByStatus(TaskItemStatus status)
    {
        bool found = false;

        foreach (TaskItem task in tasks)
        {
            if (task.Status == status)
            {
                Console.WriteLine(
                    $"{task.Id} - {task.Status} - {task.Description}"
                );

                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No tasks found with that status.");
        }
    }
}