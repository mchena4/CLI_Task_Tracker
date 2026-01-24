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

            switch(command)
            {
                case "add":
                    string description;
                    // Check arguments
                    if (args.Length == 2)
                    {
                        // Get description and add task to json file
                        description = args[1];
                        service.add_task(description);
                    }
                    else
                    {
                        Console.WriteLine("Usage: task-cli add 'task description'");
                        return;
                    }
                    break;

                case "list":
                    // Check arguments
                    if (args.Length == 1)
                    {
                        // List all tasks
                        var tasks = service.get_tasks();
                        print_tasks(tasks);
                    }
                    else if(args.Length == 2)
                    {
                        // Get status and list tasks by status
                        string status = args[1];
                        var tasks = service.get_tasks(status);
                        print_tasks(tasks);
                    }
                    else
                    {
                        Console.WriteLine("Usage: task-cli list [argument(optional)]");
                        return;
                    }
                    break;
                
                case "update":
                    // Check arguments
                    if(args.Length == 3)
                    {
                        // Check if the id argument is a valid integer
                        if (int.TryParse(args[1], out int id))
                        {
                            // Update the task with the new description
                            string new_description = args[2];
                            service.update_task(id, new_description);
                        }
                        else
                        {
                            Console.WriteLine("Invalid task ID. It should be a number!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Usage: task-cli update 'task id' 'new description'");
                    }
                    break;

                case "delete":
                    // Check arguments 
                    if (args.Length == 2)
                    {
                        // Check if the id argument is a valid integer
                        if (int.TryParse(args[1], out int id))
                        {
                            // Delete the task
                            service.delete_task(id);
                        }
                        else
                        {
                            Console.WriteLine("Invalid task ID. It should be a number!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Usage: task-cli delete 'task id'");
                    }
                    break;

                case "mark-in-progress":
                    // Check arguments
                    if(args.Length == 2)
                    {
                        // Check if id argument is a valid integer
                        if (int.TryParse(args[1], out int id))
                        {
                            // Mark the task as in-progress
                            service.mark_in_progress_task(id);
                        }
                        else
                        {
                            Console.WriteLine("Invalid task ID. It should be a number!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Usage: task-cli mark-in-progress 'task id'");
                    }
                    break;
                

                case "mark-done":
                    // Check arguments
                    if(args.Length == 2)
                    {
                        // Check if id argument is a valid integer
                        if (int.TryParse(args[1], out int id))
                        {
                            // Mark the task as done
                            service.mark_done_task(id);
                        }
                        else
                        {
                            Console.WriteLine("Invalid task ID. It should be a number!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Usage: task-cli mark-done 'task id'");
                    }
                    break;

                // Help command
                case "help":
                    Console.WriteLine("Available commands:");
                    Console.WriteLine("  add 'task description' - Add a new task");
                    Console.WriteLine("  list - List all tasks");
                    Console.WriteLine("  list to-do - List all to do tasks");
                    Console.WriteLine("  list in-progress - List all in-progress tasks");
                    Console.WriteLine("  list done - List all done tasks");
                    Console.WriteLine("  update 'task id' 'new description' - Update a task");
                    Console.WriteLine("  delete 'task id' - Delete a task");
                    Console.WriteLine("  mark-in-progress 'task id' - Mark a task as in-progress");
                    Console.WriteLine("  mark-done 'task id' - Mark a task as done");
                    break;

                default:
                    Console.WriteLine("Unknown command.");
                    break;

                // Show tasks 
                static void print_tasks(List<TaskItem> tasks)
                {
                    foreach (var t in tasks)
                    {
                        Console.WriteLine($"ID: {t.id}, Description: {t.description}, Status: {t.status}, Created At: {t.created_at}, Updated At: {t.updated_at}");
                    }
                }
            }
        }
    }
}