using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për përditësimin e një Material ekzistues.
/// </summary>
public record UpdateMaterialCommand(
    Guid MaterialId,
    string? Name = null,
    string? Description = null,
    Guid? CategoryId = null,
    string? Unit = null,
    decimal? PurchasePrice = null,
    decimal? MinimumStockLevel = null,
    string? Supplier = null,
    string? StorageLocation = null,
    bool? IsActive = null
) : IRequest<Result<UpdateMaterialResult>>;
