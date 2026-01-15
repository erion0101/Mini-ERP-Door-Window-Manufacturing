namespace MiniERPLayout.Models;

public class MaterialModel
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal? PurchasePrice { get; set; }
    public decimal StockQuantity { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public string? Supplier { get; set; }
    public string? StorageLocation { get; set; }
    public bool IsActive { get; set; }
}
