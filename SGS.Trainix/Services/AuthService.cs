using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Model;
using SGS.Trainix.Services.Contract;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SGS.Trainix.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            if (await _db.Users.AnyAsync(u => u.Email == request.Email))
                throw new InvalidOperationException("Email already registered.");

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Track = request.Track,
                Role = "Fresher",
                CurrentDay = 1,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _db.Users.Add(user);

            // Auto-unlock Day 1 for the fresher's track
            var day1Plan = await _db.TrainingPlans
                .FirstOrDefaultAsync(t => t.Track == request.Track && t.DayNumber == 1);

            if (day1Plan != null)
            {
                _db.DayProgresses.Add(new DayProgress
                {
                    UserId = user.Id,
                    TrainingPlanId = day1Plan.Id,
                    DayNumber = 1,
                    IsUnlocked = true
                });
            }

            await _db.SaveChangesAsync();
            return BuildAuthResponse(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email)
                ?? throw new UnauthorizedAccessException("Invalid credentials.");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials.");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("Account is inactive.");

            return BuildAuthResponse(user);
        }

        private AuthResponse BuildAuthResponse(User user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("Track", user.Track),
                new Claim("CurrentDay", user.CurrentDay.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds);

            return new AuthResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Name = user.Name,
                Email = user.Email,
                Track = user.Track,
                Role = user.Role,
                CurrentDay = user.CurrentDay
            };
        }
    }
}
