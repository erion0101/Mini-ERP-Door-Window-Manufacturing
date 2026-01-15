using Application.DTOs;
using Application.Extension;
using Application.Features.Commands.Command;
using Application.Services.IService;
using Domain.Entites;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class LoginCompanyHandler : IRequestHandler<LoginCommand, AuthResult>
    {
        private readonly UserManager<Employee> _userManager;
        private readonly IJwtService _jwt;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoginAttemptService _loginAttemptService;
        public LoginCompanyHandler(UserManager<Employee> userManager,IJwtService jwt,IHttpContextAccessor httpContextAccessor,
           LoginAttemptService loginAttemptService)
        {
            _userManager = userManager;
            _jwt = jwt;
            _httpContextAccessor = httpContextAccessor;
            _loginAttemptService = loginAttemptService;
        }
        public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var ip = httpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            if (_loginAttemptService.IsBlocked(ip))
                return new AuthResult(false, "Too many login attempts. Try again later.", null, null);

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "Invalid credentials", null, null);
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
            {
                _loginAttemptService.AddAttempt(ip);
                return new AuthResult(false, "Invalid credentials", null, null);
            }

            _loginAttemptService.ResetAttempts(ip);

            var roles = await _userManager.GetRolesAsync(user);
            var userRole = roles.FirstOrDefault(); 

            if (string.IsNullOrEmpty(userRole))
                return new AuthResult(false, "User has no assigned role", null, null);

            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = TokenHasher.HashToken(refreshToken);
            user.RefreshTokenIp = ip;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            return new AuthResult(true, $"Login successful - Role: {userRole}", accessToken, refreshToken);

        }
    }
}
