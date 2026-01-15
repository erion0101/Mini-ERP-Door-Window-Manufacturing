using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijimin e një Material të ri.
/// </summary>
public record CreateMaterialCommand(
    string Code,
    string Name,
    Guid CategoryId, // ID e MaterialCategory
    string? Description = null,
    string Unit = "Piece",
    decimal? PurchasePrice = null,
    decimal StockQuantity = 0,
    decimal? MinimumStockLevel = null,
    string? Supplier = null,
    string? StorageLocation = null,
    Guid? EmployeeId = null
) : IRequest<Result<CreateMaterialResult>>;
