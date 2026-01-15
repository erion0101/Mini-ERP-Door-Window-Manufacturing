using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enum;

namespace Domain.Entites;

public class Product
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
    [StringLength(100)]
    public string? Category { get; set; }
    [StringLength(50)]
    public string Unit { get; set; } = "Piece";
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Cost { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Width { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Height { get; set; }
    public GlassType? GlassType { get; set; }
    [Obsolete("Products are specifications, not inventory. Always 0 in make-to-order system.")]
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal StockQuantity { get; set; } = 0;
    
    [Obsolete("Not applicable for make-to-order products.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinimumStockLevel { get; set; }
    [Required]
    public bool IsActive { get; set; } = true;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
