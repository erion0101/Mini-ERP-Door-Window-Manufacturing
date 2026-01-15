namespace Application.DTOs;

/// <summary>
/// Result DTO për CreateCustomer command.
/// </summary>
public record CreateCustomerResult(
    Guid CustomerId,
    string CustomerName,
    string Message
);
