using TaskManager.Entities;

namespace TaskManager.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<int> CreateAsync(Category category);
        Task DeleteAsync(int id);
    }
}
