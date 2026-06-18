using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Entities;

namespace TaskManager.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly TaskDbContext _context;
        public CategoryRepository(TaskDbContext context) { _context = context; }

        public async Task<List<Category>> GetAllAsync()
            => await _context.Categories.ToListAsync();

        public async Task<Category?> GetByIdAsync(int id)
            => await _context.Categories.FindAsync(id);

        public async Task<int> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category.Id;
        }

        public async Task DeleteAsync(int id)
        {
            Category? category = await _context.Categories.FindAsync(id);
            if (category == null) return;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
