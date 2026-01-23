using TaskTrackerModel;
using TaskTrackerServices;
namespace TaskTracker
{
    class Program
    {
        static void Main(string[] args)
        {   
            // Create an instance of the TaskService
            var service = new TaskService();

            Console.WriteLine("Welcome to the Task Tracker!");

            if (args.Length == 0)
            {
                Console.WriteLine("Use: task-cli [command] '[arguments]'");
                return;
            }

            string command = args[0];
            string description = args.Length > 1 ? args[1] : string.Empty;

            switch(command)
            {
                case "add":
                    if (string.IsNullOrEmpty(description))
                    {
                        Console.WriteLine("Task description cannot be empty.");
                        return;
                    }
                    service.add_task(description);
                    break;

                case "list":
                    var tasks = service.get_tasks();
                    foreach(var task in tasks)
                    {
                        Console.WriteLine($"ID: {task.id}, Description: {task.description}, Status: {task.status}, Created At: {task.created_at}, Updated At: {task.updated_at}");
                    }
                    break;
                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }
    }
}