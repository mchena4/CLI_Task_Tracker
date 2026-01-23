using System.Text.Json;
using TaskTrackerModel;
using TaskTrackerHelper;

namespace TaskTrackerServices 
{
    public class TaskService
    {   
        // List with only tasks objects
        private List<TaskItem> tasks;
        
        // Constructor
        public TaskService()
        {
            // Load tasks from the tasks.json file
            tasks = JsonHandler.load_tasks_from_file();
        }
        public void add_task(string description)
        {
            // Create a new task object
            TaskItem new_task = new TaskItem();
            new_task.description = description;
            new_task.created_at = DateTime.Now;
            new_task.updated_at = DateTime.Now;
            new_task.status = "to-do";
            new_task.id = tasks.Count + 1;
            
            // Add and save task to the tasks.json file
            tasks.Add(new_task);
            JsonHandler.save_tasks_to_file(tasks);

            Console.WriteLine($"Task added successfully! (ID: {new_task.id})");
        }

        public List<TaskItem> get_tasks()
        {
            return tasks;
        }
    }
}