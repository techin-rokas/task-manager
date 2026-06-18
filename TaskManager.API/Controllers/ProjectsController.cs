using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Entities;
using TaskManager.Repositories;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;
        public ProjectsController(IProjectRepository projectRepository) { _projectRepository = projectRepository; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Project> projects = await _projectRepository.GetAllAsync();
            return Ok(projects.Select(p => new { p.Id, p.Name, p.Description }));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            Project? project = await _projectRepository.GetByIdAsync(id);
            if (project == null) return NotFound($"Project {id} not found.");
            return Ok(new { project.Id, project.Name, project.Description });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Name is required.");
            Project project = new() { Name = request.Name, Description = request.Description };
            int id = await _projectRepository.CreateAsync(project);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _projectRepository.DeleteAsync(id);
            return NoContent();
        }
    }

    public class CreateProjectRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
