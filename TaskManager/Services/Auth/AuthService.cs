using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TaskManager.Entities;
using TaskManager.Repositories;

namespace TaskManager.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        // hash the password before saving - plain text is never stored
        public async Task<int> RegisterAsync(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required.");
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Password is required.");
            if (request.Password.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters.");

            User? existing = await _userRepository.GetByEmailAsync(request.Email);
            if (existing != null)
                throw new ArgumentException("Email already registered.");

            User user = new()
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "User"
            };

            return await _userRepository.CreateAsync(user);
        }

        // verify hash, then issue a token - same response whether email or password is wrong
        public async Task<AuthResult?> LoginAsync(LoginRequest request)
        {
            User? user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null) return null;

            bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (passwordValid == false) return null;

            string token = GenerateJwtToken(user);
            return new AuthResult { Token = token, Role = user.Role, UserId = user.Id };
        }

        // claims (id/email/role) + HMAC-SHA256 signature, expires in 8 hours
        private string GenerateJwtToken(User user)
        {
            string secret = _configuration["Jwt:Secret"]!;
            SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(secret));
            SigningCredentials credentials = new(key, SecurityAlgorithms.HmacSha256);

            Claim[] claims =
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            ];

            JwtSecurityToken token = new(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
