using TaskManager.Entities;

namespace TaskManager.Repositories
{
    public interface ITaskItemRepository
    {
        Task<List<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<List<TaskItem>> GetByUserIdAsync(int userId);
        Task<List<TaskItem>> GetByUserEmailAsync(string email);
        Task<int> CreateAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
    }
}
