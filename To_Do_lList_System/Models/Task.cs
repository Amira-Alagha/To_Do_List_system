namespace To_Do_lList_System.Models
{
    public class Task
    {
       public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime DueTime { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public int UserId { get; set; }
        public User User { get; set; } =null;

    }
}
