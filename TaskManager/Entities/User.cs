namespace TaskManager.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        // "User" or "Admin" - drives role-based authorization
        public string Role { get; set; } = "User";

        // FK to the user's last created/updated task - stored, not computed
        public int? LastTaskId { get; set; }
        public TaskItem? LastTask { get; set; }

        public List<TaskItem> Tasks { get; set; } = new();
    }
}
