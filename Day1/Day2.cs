namespace Day1
{
    public class Task
    {
        public int Id;
        public string Status;
        public string Description;

        public Task(int id, string status, string description)
        {
            Id = id;
            Description = description;
            Status = status;
        }
    }

    public class Day2
    {
        private List<Task> tasks = new List<Task>();

        public void AddTask(Task task)
        {
            foreach (Task existingTask in tasks)
            {
                if (existingTask.Id == task.Id)
                {
                    Console.WriteLine("Task ID already exists.");
                    return;
                }
            }

            tasks.Add(task);
            Console.WriteLine("Task Added");
        }


        public void DeleteTask(int id)
        {
            Task? temp = null;
            foreach (Task task in tasks)
            {
                if (task.Id == id)
                {
                    temp = task;
                    break;
                }
            }

            if (temp == null)
            {
                Console.WriteLine("Task not found.");
                return;
            }

            tasks.Remove(temp);
            Console.WriteLine("Task Deleted");
        }


        public void CompleteTask(int id)
        {
            Task? temp = null;

            foreach (Task task in tasks)
            {
                if (task.Id == id)
                {
                    temp = task;
                    break;
                }
            }

            if (temp == null)
            {
                Console.WriteLine("Task not found.");
                return;
            }

            temp.Status = "Completed";
            Console.WriteLine("Task Status: " + temp.Status);
        }


        public void ListTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            foreach (Task task in tasks)
            {
                Console.WriteLine(task.Id + " - " + task.Status + " - " + task.Description);
            }
        }

        public void SearchTask(string searchText)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No matching tasks found.");
                return;
            }

            foreach (Task task in tasks)
            {
                if (task.Status == searchText || task.Description.Contains(searchText))
                {
                    Console.WriteLine(task);
                }
            }

        }

    }

    public class Manager
    {
        public static void Main(string[] args)
        {
            Day2 taskManage = new Day2();

            while (true)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. List tasks");
                Console.WriteLine("3. Complete task");
                Console.WriteLine("4. Delete task");
                Console.WriteLine("5. Search task");
                Console.WriteLine("6. Exit");

                Console.Write("Choose an option: ");
                String? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Enter task id: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.WriteLine("Task status has been set to : Pending ");
                        string status = "Pending";

                        Console.Write("Enter description: ");
                        string description = Console.ReadLine();

                        Task task = new Task(id, status, description);
                        taskManage.AddTask(task);
                        break;

                    case "2":
                        taskManage.ListTasks();
                        break;
                    case "3":
                        Console.Write("Enter task id: ");
                        int completeId = int.Parse(Console.ReadLine());
                        taskManage.CompleteTask(completeId);
                        break;
                    case "4":
                        Console.Write("Enter task id: ");
                        int deleteId = int.Parse(Console.ReadLine());
                        taskManage.DeleteTask(deleteId);
                        break;
                    case "5":
                        Console.Write("Enter search text: ");
                        string searchText = Console.ReadLine();
                        taskManage.SearchTask(searchText);
                        break;
                    case "6":
                        Console.WriteLine("Have a good day.");
                        return;
                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }
            }
        }
    }
}