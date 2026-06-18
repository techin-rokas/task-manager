namespace TaskManager.Services
{
    public class TaskItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string AddedBy { get; set; } = string.Empty;
    }
}
