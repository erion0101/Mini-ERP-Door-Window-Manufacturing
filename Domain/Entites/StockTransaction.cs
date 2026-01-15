using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enum;

namespace Domain.Entites;

public class StockTransaction
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(50)]
    public string TransactionNumber { get; set; } = string.Empty;

    [Required]
    public StockTransactionType TransactionType { get; set; }
    
    /// <summary>
    /// Foreign key to Product (informational/reference only, NOT for inventory tracking).
    /// Products are specifications, not stock items. Stock is tracked only via MaterialId.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Material (REQUIRED for stock transactions).
    /// Only Materials are tracked in stock, not Products.
    /// </summary>
    public Guid? MaterialId { get; set; }

    /// <summary>
    /// Foreign key to WorkOrder that triggered this stock transaction (for production tracking).
    /// Materials are consumed when WorkOrder status changes to InProgress.
    /// </summary>
    public Guid? WorkOrderId { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// Unit price at the time of transaction.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? UnitPrice { get; set; }

    /// <summary>
    /// Total amount of the transaction.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? TotalAmount { get; set; }

    /// <summary>
    /// Date and time of the transaction.
    /// </summary>
    [Required]
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Reason for the transaction (e.g., "Purchase", "Sale", "Adjustment", "Production Usage").
    /// </summary>
    [StringLength(200)]
    public string? Reason { get; set; }

    /// <summary>
    /// Reference to related document (e.g., Purchase Order number, Invoice number).
    /// </summary>
    [StringLength(100)]
    public string? ReferenceDocument { get; set; }

    /// <summary>
    /// Additional notes about the transaction.
    /// </summary>
    [StringLength(1000)]
    public string? Notes { get; set; }

    /// <summary>
    /// Foreign key to the employee who processed the transaction.
    /// </summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>
    /// Timestamp when the record was created.
    /// </summary>
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties

    /// <summary>
    /// Navigation property to the product (if applicable).
    /// </summary>
    [ForeignKey(nameof(ProductId))]
    public Product? Product { get; set; }

    /// <summary>
    /// Navigation property to the material (if applicable).
    /// </summary>
    [ForeignKey(nameof(MaterialId))]
    public Material? Material { get; set; }

    /// <summary>
    /// Navigation property to the employee who processed the transaction.
    /// </summary>
    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }

    /// <summary>
    /// Navigation property to the WorkOrder that triggered this transaction.
    /// </summary>
    [ForeignKey(nameof(WorkOrderId))]
    public WorkOrder? WorkOrder { get; set; }
}
