namespace Application.DTOs;

/// <summary>
/// DTO për rezultatin e krijimit të Product.
/// </summary>
public record CreateProductResult(
    Guid ProductId,
    string Code,
    string Name,
    int MaterialsCount,
    string Message
);
