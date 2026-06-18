using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Entities;
using TaskManager.Repositories;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoriesController(ICategoryRepository categoryRepository) { _categoryRepository = categoryRepository; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Category> categories = await _categoryRepository.GetAllAsync();
            return Ok(categories.Select(c => new { c.Id, c.Name }));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            Category? category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound($"Category {id} not found.");
            return Ok(new { category.Id, category.Name });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Name is required.");
            Category category = new() { Name = request.Name };
            int id = await _categoryRepository.CreateAsync(category);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryRepository.DeleteAsync(id);
            return NoContent();
        }
    }

    public class CreateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}
