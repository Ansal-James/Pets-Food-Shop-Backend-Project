using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PFS.Application.DTOs.Auth;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Domain.Entites;
using PFS.Domain.Enums;
using PFS.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PFS.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, ITokenService tokenService, IConfiguration configuration)
        {
            _context = context;
            _tokenService = tokenService;
            _config = configuration;
        }

        public async Task RegisterAsync(SignUpDto dto)
        {
            var normalized = NormalizeSignUpDto(dto);

            var existing = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == normalized.Username);

            if (existing != null)
                throw new AlreadyExisitException(FailureApiMessages.UserAlreadyExists);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = normalized.Username,
                Email = normalized.Email,
                PhoneNo = normalized.PhoneNo,
                PasswordHash = HashPassword(normalized.Password),
                Role = UserRole.User
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
                throw new UnAuthorizedException(FailureApiMessages.InvalidCredentials);

            if (user.IsBlocked)
                throw new UnAuthorizedException(FailureApiMessages.UserBlocked);

            var refreshToken = _tokenService.CreateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return new LoginResponseDto
            {
                Username = user.Username,
                Role = user.Role.ToString(),
                Token = _tokenService.CreateToken(user),
                RefreshToken = refreshToken
            };
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
        {
            var principal = GetPrincipalFromExpiredToken(dto.Token);
            var username = principal.Identity!.Name;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                throw new UnAuthorizedException(FailureApiMessages.InvalidCredentials);

            if (user.IsBlocked)
                throw new UnAuthorizedException(FailureApiMessages.UserBlocked);

            if (user.RefreshToken != dto.RefreshToken ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new UnAuthorizedException(FailureApiMessages.InvalidCredentials);

            var newAccessToken = _tokenService.CreateToken(user);
            var newRefreshToken = _tokenService.CreateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return new LoginResponseDto
            {
                Username = user.Username,
                Role = user.Role.ToString(),
                Token = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                throw new NotFoundException(FailureApiMessages.UserNotFound);

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);

            await _context.SaveChangesAsync();

            //  For now return token in API (TEST MODE)
            // In real app → send via email
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == dto.Token &&
                u.PasswordResetTokenExpiry > DateTime.UtcNow);

            if (user == null)
                throw new BadRequestException(FailureApiMessages.InvalidResetToken);

            user.PasswordHash = HashPassword(dto.NewPassword);

            // 🔐 Invalidate token
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            await _context.SaveChangesAsync();
        }


        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var key = _config["Jwt:Key"]
                ?? throw new Exception("JWT key not configured");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(key)),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(
                token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwt ||
                !jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException(FailureApiMessages.InvalidCredentials);
            }

            return principal;
        }

        private string HashPassword(string password)
        {
            // NOTE: For learning only. Use BCrypt/Identity in production.
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        private SignUpDto NormalizeSignUpDto(SignUpDto dto)
        {
            return new SignUpDto
            {
                Username = dto.Username?.Trim() ?? string.Empty,
                Password = dto.Password?.Trim() ?? string.Empty,
                Email = dto.Email?.Trim().ToLower() ?? string.Empty,
                PhoneNo = dto.PhoneNo?.Trim() ?? string.Empty
            };
        }
    }
}
