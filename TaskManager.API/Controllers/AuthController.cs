using Microsoft.AspNetCore.Mvc;
using TaskManager.Services;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) { _authService = authService; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                int id = await _authService.RegisterAsync(request);
                return CreatedAtAction(nameof(Register), new { id });
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            AuthResult? result = await _authService.LoginAsync(request);
            if (result == null) return Unauthorized("Invalid email or password.");
            return Ok(result);
        }
    }
}
