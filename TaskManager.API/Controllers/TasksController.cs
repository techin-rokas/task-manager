using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Services;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // any authenticated user; Roles="Admin" below restricts further
    public class TasksController : ControllerBase
    {
        // depends on the interface, not the concrete class
        private readonly ITaskItemService _taskService;
        public TasksController(ITaskItemService taskService) { _taskService = taskService; }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // ── Admin endpoints ──────────────────────────────────────────────────

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
            => Ok(await _taskService.GetAllAsync());

        [HttpGet("by-user/{userId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByUser(int userId)
            => Ok(await _taskService.GetByUserIdAsync(userId));

        [HttpGet("by-user-email/{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByUserEmail(string email)
            => Ok(await _taskService.GetByUserEmailAsync(email));

        [HttpGet("last/by-user/{userId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetLastByUser(int userId)
        {
            TaskItemDto? task = await _taskService.GetLastByUserIdAsync(userId);
            if (task == null) return NotFound("No tasks found for this user.");
            return Ok(task);
        }

        [HttpGet("last/by-user-email/{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetLastByUserEmail(string email)
        {
            TaskItemDto? task = await _taskService.GetLastByUserEmailAsync(email);
            if (task == null) return NotFound("No tasks found for this user.");
            return Ok(task);
        }

        [HttpPut("last/reset/{userId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetLastByUser(int userId)
        {
            await _taskService.ResetLastByUserIdAsync(userId);
            return NoContent();
        }

        // ── User endpoints ───────────────────────────────────────────────────

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskItemRequest request)
        {
            try
            {
                int id = await _taskService.CreateAsync(request, CurrentUserId);
                return CreatedAtAction(nameof(GetById), new { id }, new { id }); // 201
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); } // 400
        }

        // READ
        [HttpGet("my")]
        public async Task<IActionResult> GetMy()
            => Ok(await _taskService.GetByUserIdAsync(CurrentUserId));

        // READ
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                TaskItemDto? task = await _taskService.GetByIdAsync(id, CurrentUserId, User.IsInRole("Admin"));
                if (task == null) return NotFound($"Task {id} not found.");
                return Ok(task);
            }
            catch (UnauthorizedAccessException ex) { return StatusCode(StatusCodes.Status403Forbidden, ex.Message); }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateTaskItemRequest request)
        {
            try
            {
                await _taskService.UpdateAsync(id, request, CurrentUserId);
                return NoContent(); // 204
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); } // 400
            catch (UnauthorizedAccessException ex) { return StatusCode(StatusCodes.Status403Forbidden, ex.Message); } // 403
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _taskService.DeleteAsync(id, CurrentUserId, User.IsInRole("Admin"));
                return NoContent(); // 204
            }
            catch (ArgumentException ex) { return NotFound(ex.Message); } // 404
            catch (UnauthorizedAccessException ex) { return StatusCode(StatusCodes.Status403Forbidden, ex.Message); } // 403
        }

        // own last created/updated task, read from User.LastTaskId
        [HttpGet("last")]
        public async Task<IActionResult> GetLast()
        {
            TaskItemDto? task = await _taskService.GetLastByUserIdAsync(CurrentUserId);
            if (task == null) return NotFound("No tasks yet.");
            return Ok(task);
        }
    }
}
