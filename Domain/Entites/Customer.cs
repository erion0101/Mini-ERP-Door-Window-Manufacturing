using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;

public class Customer
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [StringLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;
    [StringLength(100)]
    public string? City { get; set; }
    [StringLength(100)]
    public string? State { get; set; }
    [StringLength(20)]
    public string? PostalCode { get; set; }
    [StringLength(100)]
    public string? Country { get; set; }
    [StringLength(50)]
    public string? TaxId { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? CreditLimit { get; set; }
    [Required]
    public bool IsActive { get; set; } = true;
    [StringLength(2000)]
    public string? Notes { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
