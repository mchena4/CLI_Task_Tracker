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

        // Command 'add'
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

        // Command 'list'
        public List<TaskItem> get_tasks(string status = "all")
        {
            // Return all tasks
            if (status == "all")
            {
                return tasks;
            }
            else
            // Return tasks by status
            {
                return tasks.FindAll(t => t.status == status);
            }
        }

        // Command 'update'
        public void update_task(int id, string new_description)
        {
            // Get task by id
            var task = tasks.Find(t => t.id == id);
            // Check if task exists and save changes
            if (task != null)
            {
                task.description = new_description;
                task.updated_at = DateTime.Now;
                JsonHandler.save_tasks_to_file(tasks);
                Console.WriteLine($"Task (ID: {id}) updated successfully!");
            }
            else
            {
                Console.WriteLine($"Task with ID:{id} not found.");
            }
        }

        // Command 'delete'
        public void delete_task(int id)
        {
            // Get task by id
            var task = tasks.Find(t => t.id == id);
            // Check if task exists and delete from json file
            if (task != null)
            {
                tasks.Remove(task);
                JsonHandler.save_tasks_to_file(tasks);
                Console.WriteLine($"Task (ID: {id}) deleted successfully!");
            }
            else
            {
                Console.WriteLine($"Task with ID:{id} not found.");
            }
        }

        public void mark_in_progress_task(int id)
        {
            // Get task by id
            var task = tasks.Find(t => t.id == id);
            // Check if task exists and update status
            if (task != null)
            {
                task.status = "in-progress";
                JsonHandler.save_tasks_to_file(tasks);
                Console.WriteLine($"Task (ID: {id}) marked as in-progress!");
            }
        }

        public void mark_done_task(int id)
        {
            // Get task by id
            var task = tasks.Find(t => t.id == id);
            // Check if task exists and update status
            if (task != null)
            {
                task.status = "done";
                JsonHandler.save_tasks_to_file(tasks);
                Console.WriteLine($"Task (ID: {id}) marked as done!");
            }
        }
    }
}