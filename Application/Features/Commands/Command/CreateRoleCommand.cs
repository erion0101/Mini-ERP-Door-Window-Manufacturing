using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijuar role në AspNetRoles tabelë.
/// </summary>
public record CreateRoleCommand(
    string RoleName,
    string? Description = null
) : IRequest<Result<CreateRoleResult>>;
