namespace TodoApp
{
    public class Program
    {
        static void Main()
        {
            TaskRepository repository = new TaskRepository();
            TaskService taskService = new TaskService(repository);
            ConsoleUI ui = new ConsoleUI(taskService);

            ui.Run();
        }
    }
}

