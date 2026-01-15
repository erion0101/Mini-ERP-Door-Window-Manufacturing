namespace Application.DTOs;

/// <summary>
/// DTO për rezultatin e krijimit të StockTransaction.
/// </summary>
public record CreateStockTransactionResult(
    Guid TransactionId,
    string TransactionNumber,
    string Message
);
