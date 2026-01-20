using System;

namespace Application.DTOs;

public record UpdateWorkOrderResult(
    Guid WorkOrderId,
    string WorkOrderNumber,
    string OldStatus,
    string NewStatus,
    string Message
);

