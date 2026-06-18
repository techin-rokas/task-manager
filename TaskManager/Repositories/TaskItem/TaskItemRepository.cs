using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Entities;

namespace TaskManager.Repositories
{
    // EF Core / SQL only - no business rules here
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly TaskDbContext _context;
        public TaskItemRepository(TaskDbContext context) { _context = context; }

        public async Task<List<TaskItem>> GetAllAsync()
            => await _context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Project)
                .Include(t => t.User)
                .OrderBy(t => t.Id)
                .ToListAsync();

        public async Task<TaskItem?> GetByIdAsync(int id)
            => await _context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Project)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<List<TaskItem>> GetByUserIdAsync(int userId)
            => await _context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Project)
                .Include(t => t.User)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.UpdatedAt)
                .ToListAsync();

        public async Task<List<TaskItem>> GetByUserEmailAsync(string email)
            => await _context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Project)
                .Include(t => t.User)
                .Where(t => t.User.Email == email)
                .OrderByDescending(t => t.UpdatedAt)
                .ToListAsync();

        public async Task<int> CreateAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task.Id;
        }

        public async Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            TaskItem? task = await _context.Tasks.FindAsync(id);
            if (task == null) return;
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
