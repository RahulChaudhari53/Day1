namespace TaskManager;

public class TaskServices
{
    private List<Task> tasks = new List<Task>();
    private TaskRepository taskRepository = new TaskRepository();

    public TaskServices()
    {
        tasks = taskRepository.Load();
    }

    public Task? FindById(int id)
    {
        foreach (Task task in tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }

        return null;
    }

    public void AddTask(Task task)
    {
        tasks.Add(task);
        taskRepository.Save(tasks);
        Console.WriteLine($"Task Added with id {task.Id}");
    }

    public void DeleteTask(int id)
    {
        Task? task = FindById(id);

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
        Task? task = FindById(id);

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

        foreach (Task task in tasks)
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

        foreach (Task task in tasks)
        {
            Console.WriteLine(
            $"{task.Id} - {task.Status} - {task.Description} - {task.EffectiveDate}"
            );
        }
    }

    public void SearchTask(string searchText)
    {
        bool found = false;

        foreach (Task task in tasks)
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

    public void FilterTasksByStatus(TaskStatus status)
    {
        bool found = false;

        foreach (Task task in tasks)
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