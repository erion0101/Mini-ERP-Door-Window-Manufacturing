using System;

namespace Application.DTOs;

public record CreateOrderItemResult(
    Guid OrderItemId,
    Guid OrderId,
    Guid ProductId,
    decimal Quantity,
    decimal UnitPrice,
    decimal TotalAmount,
    string Message
);
