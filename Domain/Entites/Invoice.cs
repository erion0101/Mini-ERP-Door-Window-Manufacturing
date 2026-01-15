using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;

/// <summary>
/// Represents an invoice generated for a customer order.
/// </summary>
public class Invoice
{
    /// <summary>
    /// Unique identifier for the invoice (Primary Key).
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Invoice number or reference code.
    /// </summary>
    [Required]
    [StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to the order this invoice is based on.
    /// </summary>
    [Required]
    public Guid OrderId { get; set; }

    /// <summary>
    /// Foreign key to the customer.
    /// </summary>
    [Required]
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Invoice date.
    /// </summary>
    [Required]
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Due date for payment.
    /// </summary>
    [Required]
    public DateTime DueDate { get; set; }

    /// <summary>
    /// Subtotal amount before taxes.
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    /// <summary>
    /// Tax amount.
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxAmount { get; set; } = 0;

    /// <summary>
    /// Discount amount.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    /// <summary>
    /// Total amount of the invoice.
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Amount already paid.
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; } = 0;

    /// <summary>
    /// Remaining balance to be paid.
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal BalanceAmount { get; set; }

    /// <summary>
    /// Payment status (e.g., "Pending", "Partially Paid", "Paid", "Overdue").
    /// </summary>
    [Required]
    [StringLength(50)]
    public string PaymentStatus { get; set; } = "Pending";

    /// <summary>
    /// Date when payment was completed (if fully paid).
    /// </summary>
    public DateTime? PaymentDate { get; set; }

    /// <summary>
    /// Payment method used (e.g., "Cash", "Bank Transfer", "Credit Card").
    /// </summary>
    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    /// <summary>
    /// Additional notes or terms.
    /// </summary>
    [StringLength(2000)]
    public string? Notes { get; set; }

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
    /// Navigation property to the order.
    /// </summary>
    [ForeignKey(nameof(OrderId))]
    public Order Order { get; set; } = null!;

    /// <summary>
    /// Navigation property to the customer.
    /// </summary>
    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;
}
