using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateRoleCommand - krijon role në AspNetRoles tabelë.
/// </summary>
public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, Result<CreateRoleResult>>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IAuditLogService _auditLogService;

    public CreateRoleHandler(RoleManager<IdentityRole<Guid>> roleManager, IAuditLogService auditLogService)
    {
        _roleManager = roleManager;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateRoleResult>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var existingRole = await _roleManager.FindByNameAsync(request.RoleName);
        if (existingRole != null)
        {
            return Result<CreateRoleResult>.Failure($"Role '{request.RoleName}' already exists.");
        }

        var role = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = request.RoleName,
            NormalizedName = request.RoleName.ToUpperInvariant(),
            ConcurrencyStamp = Guid.NewGuid().ToString() // Vendos ConcurrencyStamp eksplicitisht
        };

        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result<CreateRoleResult>.Failure($"Failed to create role: {errors}");
        }

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "Role",
            entityId: role.Id.ToString(),
            action: "Create",
            description: $"Role '{role.Name}' u krijua me sukses",
            newValues: new
            {
                Id = role.Id,
                Name = role.Name,
                NormalizedName = role.NormalizedName
            },
            cancellationToken: cancellationToken);

        var roleResult = new CreateRoleResult(
            RoleId: role.Id,
            RoleName: role.Name!,
            Message: $"Role '{request.RoleName}' created successfully."
        );

        return Result<CreateRoleResult>.Success(roleResult);
    }
}
