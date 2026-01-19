namespace Application.DTOs;

public record GenerateInvoiceResult(
    Guid InvoiceId,
    string InvoiceNumber,
    Guid OrderId,
    string Message
);

