using System.Text.Json;
using TaskTrackerModel;
using TaskTrackerHelper;

namespace TaskTrackerServices 
{
    public class TaskService
    {   
        // List with only tasks objects
        private List<TaskItem> _tasks;
        
        // Constructor
        public TaskService()
        {
            // Load tasks from the tasks.json file
            _tasks = JsonHandler.LoadTasksFromFile();
        }

        // Command 'add'
        public void AddTask(string description)
        {
            // Create a new task object
            TaskItem newTask = new TaskItem();
            newTask.Description = description;
            newTask.CreatedAt = DateTime.Now;
            newTask.UpdatedAt = DateTime.Now;
            newTask.Status = "to-do";
            newTask.Id = _tasks.Count + 1;
            
            // Add and save task to the tasks.json file
            _tasks.Add(newTask);
            JsonHandler.SaveTasksToFile(_tasks);

            Console.WriteLine($"Task added successfully! (ID: {newTask.Id})");
        }

        // Command 'list'
        public List<TaskItem> GetTasks(string status = "all")
        {
            // Return all tasks
            if (status == "all")
            {
                return _tasks;
            }
            else
            // Return tasks by status
            {
                return _tasks.FindAll(t => t.Status == status);
            }
        }

        // Command 'update'
        public void UpdateTask(int id, string newDescription)
        {
            // Get task by id
            var task = _tasks.Find(t => t.Id == id);
            // Check if task exists and save changes
            if (task != null)
            {
                task.Description = newDescription;
                task.UpdatedAt = DateTime.Now;
                JsonHandler.SaveTasksToFile(_tasks);
                Console.WriteLine($"Task (ID: {id}) updated successfully!");
            }
            else
            {
                Console.WriteLine($"Task with ID:{id} not found.");
            }
        }

        // Command 'delete'
        public void DeleteTask(int id)
        {
            // Get task by id
            var task = _tasks.Find(t => t.Id == id);
            // Check if task exists and delete from json file
            if (task != null)
            {
                _tasks.Remove(task);
                JsonHandler.SaveTasksToFile(_tasks);
                Console.WriteLine($"Task (ID: {id}) deleted successfully!");
            }
            else
            {
                Console.WriteLine($"Task with ID:{id} not found.");
            }
        }

        public void MarkInProgressTask(int id)
        {
            // Get task by id
            var task = _tasks.Find(t => t.Id == id);
            // Check if task exists and update status
            if (task != null)
            {
                task.Status = "in-progress";
                JsonHandler.SaveTasksToFile(_tasks);
                Console.WriteLine($"Task (ID: {id}) marked as in-progress!");
            }
        }

        public void MarkDoneTask(int id)
        {
            // Get task by id
            var task = _tasks.Find(t => t.Id == id);
            // Check if task exists and update status
            if (task != null)
            {
                task.Status = "done";
                JsonHandler.SaveTasksToFile(_tasks);
                Console.WriteLine($"Task (ID: {id}) marked as done!");
            }
        }
    }
}