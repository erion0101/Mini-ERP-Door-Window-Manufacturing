using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Domain.Entites;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për UpdateUserRoleCommand.
/// </summary>
public class UpdateUserRoleHandler : IRequestHandler<UpdateUserRoleCommand, Result<bool>>
{
    private readonly UserManager<Employee> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IAuditLogService _auditLogService;

    public UpdateUserRoleHandler(
        UserManager<Employee> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IAuditLogService auditLogService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _auditLogService = auditLogService;
    }

    public async Task<Result<bool>> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        // Gjej user
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            return Result<bool>.Failure($"User me ID '{request.UserId}' nuk u gjet.");
        }

        // Gjej role të re
        var newRole = await _roleManager.FindByIdAsync(request.NewRoleId.ToString());
        if (newRole == null)
        {
            return Result<bool>.Failure($"Role me ID '{request.NewRoleId}' nuk u gjet.");
        }

        // Merr roles aktuale të userit
        var currentRoles = await _userManager.GetRolesAsync(user);

        // Hiq userin nga të gjitha roles aktuale
        if (currentRoles.Any())
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                var errors = string.Join(", ", removeResult.Errors.Select(e => e.Description));
                return Result<bool>.Failure($"Dështoi heqja e roleve: {errors}");
            }
        }

        // Shto userin në role të re
        var addResult = await _userManager.AddToRoleAsync(user, newRole.Name!);
        if (!addResult.Succeeded)
        {
            var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
            return Result<bool>.Failure($"Dështoi shtimi i rolit: {errors}");
        }

        // Përditëso UpdatedAt
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "User",
            entityId: user.Id.ToString(),
            action: "Update",
            description: $"User '{user.FirstName} {user.LastName}' ({user.Email}) role u përditësua nga '{string.Join(", ", currentRoles)}' në '{newRole.Name}'",
            oldValues: new
            {
                UserId = user.Id,
                Email = user.Email,
                OldRoles = currentRoles.ToList()
            },
            newValues: new
            {
                UserId = user.Id,
                Email = user.Email,
                NewRole = newRole.Name
            },
            cancellationToken: cancellationToken);

        return Result<bool>.Success(true);
    }
}
