using Admin_Api.Conifgs;
using Admin_Api.Dtos;
using Admin_Api.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Admin_Api.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;

        public AuthService(AppDbContext context, IOptions<JwtSettings> jwtSettings, ILogger<AuthService> logger)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 10);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }

        public async Task<AuthResponse> GenerateTokenAsync(User user)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);
                var expiresAt = DateTime.UtcNow.AddMinutes(15);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new System.Security.Claims.ClaimsIdentity(new[]
                    {
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Name),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role),
                    }),
                    Expires = expiresAt,
                    Issuer = _jwtSettings.Issuer,
                    Audience = _jwtSettings.Audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var accessToken = tokenHandler.WriteToken(token);
                var refreshToken = GenerateRefreshToken();

                var refreshTokenEntity = new RefreshToken
                {
                    Token = refreshToken,
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(7)
                };

                _context.RefreshTokens.Add(refreshTokenEntity);
                await _context.SaveChangesAsync();
          

                return new AuthResponse
                {
                    UserId = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = expiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating JWT token for user {UserId}", user.Id);
                throw;
            }
        }
        

        // Register user
        public async Task<User> RegisterAsync(RegisterDto dto)
        {
            try
            {
                // Check if email already exists
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == dto.Email && !u.IsDeleted);
                if (existingUser != null)
                    throw new InvalidOperationException("Email already registered");

                // Validate passwords match
                if (dto.Password != dto.ConfirmPassword)
                    throw new InvalidOperationException("Passwords do not match");

                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = HashPassword(dto.Password),
                    IsVerified = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user with email {Email}", dto.Email);
                throw;
            }
        }

        // Login user
        public async Task<User?> LoginAsync(LoginDto dto)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email && !u.IsDeleted);
                if (user == null)
                    return null;

                if (!VerifyPassword(dto.Password, user.Password))
                    return null;

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in user with email {Email}", dto.Email);
                throw;
            }
        }

        public async Task<AuthResponse?> RefreshAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshToken && !x.IsRevoked);

            if (token == null || token.ExpiryDate < DateTime.UtcNow)
                return null;

            // revoke old token
            token.IsRevoked = true;

            return await GenerateTokenAsync(token.User);
        }
    }
}
