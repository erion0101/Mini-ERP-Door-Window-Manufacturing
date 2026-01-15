using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijimin e një Order (porosi nga Customer).
/// OrderNumber gjenerohet automatikisht.
/// </summary>
public record CreateOrderCommand(
    Guid CustomerId,
    Guid? EmployeeId = null,
    DateTime? ExpectedDeliveryDate = null,
    decimal TaxAmount = 0,
    decimal DiscountAmount = 0,
    string? DeliveryAddress = null,
    string? Notes = null
) : IRequest<Result<CreateOrderResult>>;
