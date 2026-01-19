namespace Application.DTOs;

public record ApproveOrderResult(
    Guid OrderId,
    string OrderNumber,
    string Status,
    string Message
);

