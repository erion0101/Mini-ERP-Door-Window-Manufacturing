using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për përditësimin e role të userit.
/// </summary>
public record UpdateUserRoleCommand(
    Guid UserId,
    Guid NewRoleId
) : IRequest<Result<bool>>;
