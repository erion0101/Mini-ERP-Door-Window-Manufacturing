using Application.Services.IService;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Domain.Entites;
using Application.DTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Application.Extension;

namespace Application.Services.Service
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
        private readonly UserManager<Employee> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtService(IConfiguration config,
              UserManager<Employee> userManager,
        IHttpContextAccessor httpContextAccessor)
        {
            _config = config;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public string GenerateToken(Employee user, IList<string> roles)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Name, user.Email ?? ""),
            new Claim("FirstName", user.FirstName ?? ""),
            new Claim("LastName", user.LastName ?? "")
        };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        public async Task<AuthResult> RefreshTokenAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return new AuthResult(false, "No HttpContext", null, null);

            // Get refresh token from HttpOnly cookie (not from request body or Authorization header)
            if (!httpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshTokenCookie))
            {
                return new AuthResult(false, "No refresh token found", null, null);
            }

            // Hash the cookie token to compare with database
            var hashedToken = TokenHasher.HashToken(refreshTokenCookie);

            // Find user by refresh token (hashed)
            var allUsers = _userManager.Users.ToList(); // Get all users (small user base expected)
            Employee? user = null;

            foreach (var u in allUsers)
            {
                if (!string.IsNullOrEmpty(u.RefreshToken) && u.RefreshToken == hashedToken)
                {
                    user = u;
                    break;
                }
            }

            if (user == null)
                return new AuthResult(false, "Invalid refresh token", null, null);

            // Verify refresh token is not expired
            if (user.RefreshTokenExpiry < DateTime.UtcNow)
                return new AuthResult(false, "Refresh token expired", null, null);

            // Verify IP binding (optional security check)
            var currentIp = httpContext.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(user.RefreshTokenIp) && user.RefreshTokenIp != currentIp)
                return new AuthResult(false, "IP mismatch", null, null);

            // Generate new tokens
            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = GenerateToken(user, roles);
            var newRefreshToken = GenerateRefreshToken();

            // Update refresh token in database (hashed)
            user.RefreshToken = TokenHasher.HashToken(newRefreshToken);
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.RefreshTokenIp = currentIp;
            await _userManager.UpdateAsync(user);

            // Return new tokens (refresh token will be set in cookie by controller)
            return new AuthResult(true, "Token refreshed", newAccessToken, newRefreshToken);
        }
    }
}
