namespace TaskManager.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; } = "Todo";
        public DateTime UpdatedAt { get; set; }

        // id only, not the category/project name - keeps the table normalized
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
