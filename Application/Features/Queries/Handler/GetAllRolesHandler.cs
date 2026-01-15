using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Queries.Handler;

/// <summary>
/// Handler për GetAllRolesQuery.
/// </summary>
public class GetAllRolesHandler : IRequestHandler<GetAllRolesQuery, Result<List<RoleDto>>>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public GetAllRolesHandler(RoleManager<IdentityRole<Guid>> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Result<List<RoleDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = _roleManager.Roles
            .OrderBy(r => r.Name)
            .ToList();

        var roleDtos = roles.Select(r => new RoleDto
        {
            Id = r.Id,
            Name = r.Name ?? string.Empty
        }).ToList();

        return Result<List<RoleDto>>.Success(roleDtos);
    }
}
