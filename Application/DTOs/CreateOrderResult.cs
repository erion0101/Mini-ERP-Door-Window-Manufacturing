using System;

namespace Application.DTOs;

public record CreateOrderResult(
    Guid OrderId,
    string OrderNumber,
    decimal TotalAmount,
    string Message
);
