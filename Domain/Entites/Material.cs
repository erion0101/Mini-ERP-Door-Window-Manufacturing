using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;
public class Material
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public Guid? CategoryId { get; set; }

    /// <summary>
    /// Unit of measurement (e.g., "Kg", "Meter", "Piece", "Liter").
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Unit { get; set; } = "Piece";

    /// <summary>
    /// Standard purchase price per unit.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? PurchasePrice { get; set; }

    /// <summary>
    /// Current stock quantity available.
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal StockQuantity { get; set; } = 0;

    /// <summary>
    /// Minimum stock level for reorder alerts.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinimumStockLevel { get; set; }

    /// <summary>
    /// Supplier name or identifier.
    /// </summary>
    [StringLength(200)]
    public string? Supplier { get; set; }

    /// <summary>
    /// Location where the material is stored (warehouse, shelf, etc.).
    /// </summary>
    [StringLength(200)]
    public string? StorageLocation { get; set; }

    /// <summary>
    /// Indicates if the material is currently active and available for use.
    /// </summary>
    [Required]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Timestamp when the record was created.
    /// </summary>
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Timestamp when the record was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties

    /// <summary>
    /// Navigation property to the material category.
    /// </summary>
    [ForeignKey(nameof(CategoryId))]
    public MaterialCategory Category { get; set; } = null!;

    /// <summary>
    /// Collection of products that use this material (Many-to-Many relationship).
    /// </summary>
    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    /// <summary>
    /// Collection of stock transactions for this material.
    /// </summary>
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
