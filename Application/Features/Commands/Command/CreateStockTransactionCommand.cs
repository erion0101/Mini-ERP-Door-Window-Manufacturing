using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Enum;
using MediatR;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijimin e një StockTransaction (shtim ose zbritje stock).
/// </summary>
public record CreateStockTransactionCommand(
    Guid MaterialId,
    StockTransactionType TransactionType, // In ose Out
    decimal Quantity,
    decimal? UnitPrice = null,
    string? Reason = null,
    string? ReferenceDocument = null,
    string? Notes = null,
    Guid? EmployeeId = null
) : IRequest<Result<CreateStockTransactionResult>>;
