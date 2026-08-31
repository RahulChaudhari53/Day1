using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

public abstract class Entity
{
    private static int nextId = 1;

    public int Id { get; private set; }

    protected Entity()
    {
        Id = nextId;
        nextId++;
    }
}

public enum TaskStatus
{
    New,
    Pending,
    Completed
}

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


public class Day3
{
    private List<Task> tasks = new List<Task>();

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


public class Manager
{
    public static void Main(string[] args)
    {
        Day3 taskManage = new Day3();

        while (true)
        {
            Console.WriteLine("------------------------------");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. List current tasks");
            Console.WriteLine("3. List all tasks");
            Console.WriteLine("4. Complete task");
            Console.WriteLine("5. Delete task");
            Console.WriteLine("6. Search task");
            Console.WriteLine("7. Filter tasks by status");
            Console.WriteLine("8. Exit");


            Console.Write("Choose an option: ");
            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.Write("Enter task status (New, Pending, Completed): ");
                    string? statusInput = Console.ReadLine();

                    if (!Enum.TryParse<TaskStatus>(
                        statusInput,
                        true,
                        out TaskStatus status))
                    {
                        Console.WriteLine("Invalid status.");
                        break;
                    }

                    Console.Write("Enter description: ");
                    string? description = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(description))
                    {
                        Console.WriteLine("Description cannot be empty.");
                        break;
                    }

                    Console.Write("Enter release date (yyyy-MM-dd): ");

                    String? inputDate = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(inputDate) ||
                        !Regex.IsMatch(input, @"^\d{4}-\d{2}-\d{2}$"))
                    { 
                        Console.WriteLine("I/nvalid date format. Please use yyyy-MM-dd.");
                        break;
                    }

                    if (!DateOnly.TryParse(inputDate, out DateOnly givenEffectiveDate))
                    {
                        Console.WriteLine("Invalid date.");
                        break;
                    }

                    Task task = new Task(status, description, givenEffectiveDate);
                    taskManage.AddTask(task);
                    break;

                case "2":
                    taskManage.ListCurrentTasks();
                    break;

                case "3":
                    taskManage.ListAllTasks();
                    break;

                case "4":
                    Console.Write("Enter task id: ");

                    if (!int.TryParse(Console.ReadLine(), out int completeId))
                    {
                        Console.WriteLine("Invalid task id.");
                        break;
                    }

                    taskManage.CompleteTask(completeId);
                    break;

                case "5":
                    Console.Write("Enter task id: ");

                    if (!int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        Console.WriteLine("Invalid task id.");
                        break;
                    }

                    taskManage.DeleteTask(deleteId);
                    break;

                case "6":
                    Console.Write("Enter search text: ");
                    string? searchText = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(searchText))
                    {
                        Console.WriteLine("Search text cannot be empty.");
                        break;
                    }

                    taskManage.SearchTask(searchText);
                    break;

                case "7":
                    Console.Write("Enter status (New, Pending, Completed): ");
                    string? filterInput = Console.ReadLine();

                    if (!Enum.TryParse<TaskStatus>(
                        filterInput,
                        true,
                        out TaskStatus filterStatus))
                    {
                        Console.WriteLine("Invalid status.");
                        break;
                    }

                    taskManage.FilterTasksByStatus(filterStatus);
                    break;

                case "8":
                    Console.WriteLine("Have a good day.");
                    return;

                default:
                    Console.WriteLine("Invalid input.");
                    break;
            }
        }
    }
}



