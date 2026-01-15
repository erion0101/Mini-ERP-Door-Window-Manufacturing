namespace Application.DTOs;

/// <summary>
/// DTO për Material entity për API responses.
/// </summary>
public class MaterialDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryCodePrefix { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal? PurchasePrice { get; set; }
    public decimal StockQuantity { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public string? Supplier { get; set; }
    public string? StorageLocation { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
