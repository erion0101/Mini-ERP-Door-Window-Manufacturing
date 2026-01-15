using System;

namespace Application.DTOs;

public record CreateWorkOrderResult(
    Guid WorkOrderId,
    string WorkOrderNumber,
    Guid OrderId,
    Guid OrderItemId,
    string Message
);
