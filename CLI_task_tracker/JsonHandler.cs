using TaskTrackerModel;
using System.Text.Json;

namespace TaskTrackerHelper 
{
    public static class JsonHandler
    {
        private static readonly string _filepath = "tasks.json";

        // Save tasks to the tasks.json file with a list of tasks objects
        public static void SaveTasksToFile(List<TaskItem> tasks)
        {
            // Serialize list to json format
            var options = new JsonSerializerOptions {WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(tasks, options);
            // Save the tasks into the tasks.json file
            File.WriteAllText(_filepath, jsonString);
        }

        public static List<TaskItem> LoadTasksFromFile()
        {
            // Check if the tasks.json file exists
            if(!File.Exists(_filepath))
            {
                // Create a new list of tasks
                return new List<TaskItem>();
            }

            try{
                // Read the tasks from the tasks.json file
                string jsonString = File.ReadAllText(_filepath);
                if(string.IsNullOrEmpty(jsonString))
                {
                    // If the json string is null or empty, create a new list of tasks
                    return new List<TaskItem>();
                }

                // Deserialize the json string into a list of tasks
                // If deserialization is null, create a new list of tasks
                return JsonSerializer.Deserialize<List<TaskItem>>(jsonString) ?? new List<TaskItem>();
            } 
            catch(JsonException)
            {
                Console.WriteLine("Error: Corrupted tasks.json file. Creating a new tasks list.");
                return new List<TaskItem>();
            }
        }
    }
}