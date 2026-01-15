using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using Domain.Entites;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Services.IService;
namespace Application.Features.Commands.Handler
{
    public class RegisterEmployeHandler : IRequestHandler<RegisterEmployeCommand, Result<AuthResult>>
    {
          private readonly UserManager<Employee> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IJwtService _jwt;
        private readonly IAuditLogService _auditLogService;

        public RegisterEmployeHandler(
            UserManager<Employee> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            IJwtService jwt,
            IAuditLogService auditLogService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = jwt;
            _auditLogService = auditLogService;
        }

        public async Task<Result<AuthResult>> Handle(RegisterEmployeCommand request, CancellationToken cancellationToken)
        {
            // Kontrollo nëse email ekziston
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return Result<AuthResult>.Failure("Email already exists");

            // Krijo user
            var user = new Employee
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                UserName = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                Salary = request.Salary,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow,

            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<AuthResult>.Failure(errors);
            }

            // Shto userin në role me RoleId që vjen nga command
            var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());
            if (role == null)
                return Result<AuthResult>.Failure("Role not found");

            await _userManager.AddToRoleAsync(user, role.Name);

            // Gjenero JWT dhe Refresh Token
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwt.GenerateToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken();

            // Ruaj Refresh Token në user entity
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            // Krijo audit log
            await _auditLogService.LogActionAsync(
                entityName: "User",
                entityId: user.Id.ToString(),
                action: "Create",
                description: $"Employee '{user.FirstName} {user.LastName}' ({user.Email}) u krijua me role '{role.Name}'",
                newValues: new
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber,
                    RoleId = role.Id,
                    RoleName = role.Name,
                    Salary = user.Salary
                },
                cancellationToken: cancellationToken);

            var authResult = new AuthResult(true, "Employee registered successfully", accessToken, refreshToken);
            return Result<AuthResult>.Success(authResult);
        }
    }
}