using System.Text.RegularExpressions;

namespace TaskManager;

public class Manager
{
    public static void Main(string[] args)
    {
        TaskServices taskManage = new TaskServices();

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

                    if (!Enum.TryParse<TaskItemStatus>(
                        statusInput,
                        true,
                        out TaskItemStatus status))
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

                    string? inputDate = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(inputDate) ||
                        !Regex.IsMatch(inputDate, @"^\d{4}-\d{2}-\d{2}$"))
                    {
                        Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
                        break;
                    }

                    if (!DateOnly.TryParse(inputDate, out DateOnly givenEffectiveDate))
                    {
                        Console.WriteLine("Invalid date.");
                        break;
                    }

                    TaskItem task = new TaskItem(status, description, givenEffectiveDate);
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

                    if (!Enum.TryParse<TaskItemStatus>(
                        filterInput,
                        true,
                        out TaskItemStatus filterStatus))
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