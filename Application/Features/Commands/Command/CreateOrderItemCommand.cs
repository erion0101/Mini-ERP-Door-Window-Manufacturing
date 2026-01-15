using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për shtimin e një OrderItem në Order.
/// OrderItem lidh Product me Order dhe llogarit TotalAmount bazuar në Quantity dhe Product.Price.
/// </summary>
public record CreateOrderItemCommand(
    Guid OrderId,
    Guid ProductId,
    decimal Quantity,
    decimal? DiscountPercentage = null,
    string? Specifications = null
) : IRequest<Result<CreateOrderItemResult>>;
