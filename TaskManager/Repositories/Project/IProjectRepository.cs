using TaskManager.Entities;

namespace TaskManager.Repositories
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task<int> CreateAsync(Project project);
        Task DeleteAsync(int id);
    }
}
