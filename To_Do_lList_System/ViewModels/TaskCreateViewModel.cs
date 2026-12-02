namespace To_Do_lList_System.ViewModels
{
    public class TaskCreateViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueTime { get; set; }

        public int UserId { get; set; }

        public IFormFile? File { get; set; }
    }
}
