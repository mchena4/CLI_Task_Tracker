
namespace TaskTrackerModel{
//Properties for Task
    public class TaskItem
    {
        public int id { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}