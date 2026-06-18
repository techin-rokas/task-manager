namespace TaskManager.Services
{
    public class CreateTaskItemRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; } = "Todo";
        public int CategoryId { get; set; }
        public int ProjectId { get; set; }
    }

    public interface ITaskItemService
    {
        Task<List<TaskItemDto>> GetAllAsync();
        Task<TaskItemDto?> GetByIdAsync(int id, int requestingUserId, bool isAdmin);
        Task<List<TaskItemDto>> GetByUserIdAsync(int userId);
        Task<List<TaskItemDto>> GetByUserEmailAsync(string email);
        Task<TaskItemDto?> GetLastByUserIdAsync(int userId);
        Task<TaskItemDto?> GetLastByUserEmailAsync(string email);
        Task<int> CreateAsync(CreateTaskItemRequest request, int userId);
        Task UpdateAsync(int taskId, CreateTaskItemRequest request, int userId);
        Task DeleteAsync(int id, int requestingUserId, bool isAdmin);
        Task ResetLastByUserIdAsync(int userId);
    }
}
