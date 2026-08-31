class Program
{
    static void Main()
    {
        List<WorkItem> tasks = new List<WorkItem>
        {
            new WorkItem(1, "Bug Fix", 2),
            new WorkItem(2, "Code Review", 5),
            new WorkItem(3, "Documentation", 1),
            new WorkItem(4, "Database Update", 4),
            new WorkItem(5, "UI Design", 3),
            new WorkItem(6, "API Development", 5),
            new WorkItem(7, "Testing", 4),
            new WorkItem(8, "Security Check", 5),
            new WorkItem(9, "Performance Optimization", 3),
            new WorkItem(10, "Write Unit Tests", 4)
        };


        int choice;

        do
        {
            Console.WriteLine("\n===== Work Item Menu =====");
            Console.WriteLine("1. Display Tasks");
            Console.WriteLine("2. Sort Tasks by Priority");
            Console.WriteLine("3. Show High Priority Tasks");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\nAll Tasks:");

                    foreach (WorkItem task in tasks)
                    {
                        Console.WriteLine(
                            $"ID: {task.Id}, Title: {task.Title}, Priority: {task.Priority}"
                        );
                    }
                    break;

                case 2:
                    tasks.Sort();

                    Console.WriteLine("\nTasks Sorted by Priority:");

                    foreach (WorkItem task in tasks)
                    {
                        Console.WriteLine(
                            $"{task.Title} - Priority {task.Priority}"
                        );
                    }
                    break;

                case 3:
                    Console.WriteLine("\nHigh Priority Tasks:");

                    foreach (WorkItem task in tasks)
                    {
                        switch (task.Priority)
                        {
                            case 5:
                                Console.WriteLine(
                                    $"{task.Title} - Priority {task.Priority}"
                                );
                                break;

                            case 4:
                                Console.WriteLine(
                                    $"{task.Title} - Priority {task.Priority}"
                                );
                                break;

                            default:
                                break;
                        }
                    }
                    break;

                case 4:
                    Console.WriteLine("\nExiting program...");
                    break;

                default:
                    Console.WriteLine("\nInvalid choice. Please try again.");
                    break;
            }

        } while (choice != 4);
    }
}
