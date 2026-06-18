using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Entities;

namespace TaskManager.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly TaskDbContext _context;
        public ProjectRepository(TaskDbContext context) { _context = context; }

        public async Task<List<Project>> GetAllAsync()
            => await _context.Projects.ToListAsync();

        public async Task<Project?> GetByIdAsync(int id)
            => await _context.Projects.FindAsync(id);

        public async Task<int> CreateAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project.Id;
        }

        public async Task DeleteAsync(int id)
        {
            Project? project = await _context.Projects.FindAsync(id);
            if (project == null) return;
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}
