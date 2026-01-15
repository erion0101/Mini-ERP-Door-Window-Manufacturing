using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijimin e një MaterialCategory të re.
/// </summary>
public record CreateMaterialCategoryCommand(
    string Name,
    string CodePrefix, // Prefix për Code (p.sh. "GLASS", "HANDLE", "ALUMINI")
    string? Description = null
) : IRequest<Result<CreateMaterialCategoryResult>>;
