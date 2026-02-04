namespace TodoApp
{
    public class ConsoleUI
    {
        private TaskService _taskService;
        public ConsoleUI(TaskService taskService)
        {
            _taskService = taskService;
        }

        public void Run()
        {
            while (true)
            {
                DisplayMenus();

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    AddTask();
                }
                else if (choice == "2")
                {
                    ViewAllTasks();
                }
                else if (choice == "3")
                {
                    MarkAsComplete();
                }
                else if (choice == "4")
                {
                    DeleteTask();
                }
                else if (choice == "5")
                {
                    FilterByStatus();
                }
                else if (choice == "6")
                {
                    FilterByType();
                }
                else if (choice == "7")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option!");
                }
            }
        }

        private void DisplayMenus()
        {
            Console.WriteLine("\n=== Task Management System ===");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View All Tasks");
            Console.WriteLine("3. Mark Task as Complete");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Filter by Status");
            Console.WriteLine("6. Filter by Type");
            Console.WriteLine("7. Exit");
            Console.Write("\nChoose an option: ");
        }

        private void AddTask()
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Description: ");
            string description = Console.ReadLine();

            DateTime dueDate = GetValidDate("Enter Due Date (yyyy-MM-dd): ");
            TaskType taskType = GetValidTaskType("Enter task type (Personal/Work/Shopping): ");

            _taskService.AddTask(title, description, dueDate, taskType);

            Console.WriteLine("Task added successfully!\n");
        }
        private void ViewAllTasks()
        {
            List<Task> tasks = _taskService.GetAllTasks();

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found!");
                return;
            }

            Console.WriteLine("\n=== All Tasks ===");

            DisplayTasks(tasks);
        }

        private void MarkAsComplete()
        {
            int id = GetValidInteger("Enter Task ID to mark as complete: ");

            if (_taskService.MarkTaskAsComplete(id) == null)
            {
                Console.WriteLine("Task not found");
                return;
            }

            Console.WriteLine("Task marked as complete!");
        }

        private void DeleteTask()
        {
            int id = GetValidInteger("Enter Task ID to delete: ");

            if (_taskService.DeleteTask(id))
            {
                Console.WriteLine("Task deleted successfully!");
                return;
            }
        }

        private void FilterByStatus()
        {
            Console.Write("Enter status (Completed/Pending): ");
            string status = Console.ReadLine();

            bool isCompleted = status.ToLower() == "completed";
            
            List<Task> filteredTasks = _taskService.GetTaskByStatus(isCompleted);

            if (filteredTasks.Count == 0)
            {
                Console.WriteLine("No tasks found!");
                return;
            }        

            Console.WriteLine($"\n=== {status} Tasks ===");

            DisplayTasks(filteredTasks);
        }

        private void FilterByType()
        {
            TaskType taskType = GetValidTaskType("Enter task type (Personal/Work/Shopping): ");

            List<Task> filteredTasks = _taskService.GetTaskByType(taskType);
            
            if (filteredTasks.Count == 0)
            {
                Console.WriteLine("No tasks found!");
                return;
            }

            Console.WriteLine($"\n=== {taskType} Tasks ===");

            DisplayTasks(filteredTasks);
        }

        private void DisplayTasks(List<Task> tasks)
        {
            foreach (Task t in tasks)
            {
                Console.WriteLine($"Id: {t.Id} | Title: {t.Title} | Task-type: {t.Type} | Due-Date: {t.DueDate} | Task-Status: {(t.IsCompleted ? "Completed" : "Pending")}");
                Console.WriteLine($"   Description: {t.Description}");
                Console.WriteLine();
            }
        }
        private DateTime GetValidDate(string prompt)
        {
            DateTime result;
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Invalid date! Please user format yyyy-MM-dd");
                }
            }
        }

        private TaskType GetValidTaskType(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (Enum.TryParse<TaskType>(Console.ReadLine(), out TaskType result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Invalid type! Please choose: Personal, Work, or Shopping");
                }
            }
        }

        private int GetValidInteger(string prompt)
        {
            int result;
            while(true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a valid number.");
                }
            }
        }

    }
}