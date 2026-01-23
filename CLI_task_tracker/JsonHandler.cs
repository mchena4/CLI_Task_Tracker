using TaskTrackerModel;
using System.Text.Json;

namespace TaskTrackerHelper 
{
    public static class JsonHandler
    {
        private static readonly string filepath = "tasks.json";

        // Save tasks to the tasks.json file with a list of tasks objects
        public static void save_tasks_to_file(List<TaskItem> tasks)
        {
            // Serialize list to json format
            var options = new JsonSerializerOptions {WriteIndented = true};
            string json_string = JsonSerializer.Serialize(tasks, options);
            // Save the tasks into the tasks.json file
            File.WriteAllText(filepath, json_string);
        }

        public static List<TaskItem> load_tasks_from_file()
        {
            // Check if the tasks.json file exists
            if(!File.Exists(filepath))
            {
                // Create a new list of tasks
                return new List<TaskItem>();
            }

            // Read the tasks from the tasks.json file
            string json_string = File.ReadAllText(filepath);
            // Deserialize the json string into a list of tasks
            // If deserialization is null, create a new list of tasks
            return JsonSerializer.Deserialize<List<TaskItem>>(json_string) ?? new List<TaskItem>();
        }
    }
}