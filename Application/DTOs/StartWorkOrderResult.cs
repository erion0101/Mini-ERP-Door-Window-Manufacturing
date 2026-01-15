using System;

namespace Application.DTOs;

public record StartWorkOrderResult(
    Guid WorkOrderId,
    string WorkOrderNumber,
    int MaterialsConsumedCount,
    string Message
);
