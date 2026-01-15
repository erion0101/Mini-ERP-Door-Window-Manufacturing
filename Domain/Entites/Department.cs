using System.ComponentModel.DataAnnotations;

namespace Domain.Entites;

/// <summary>
/// Represents a department within the door and window manufacturing company.
/// </summary>
public class Department
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Description { get; set; }
    public Guid? ManagerId { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(18,2)")]
    public decimal? Budget { get; set; }
    [Required]
    public bool IsActive { get; set; } = true;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties

    /// <summary>
    /// Navigation property to the manager employee.
    /// </summary>
    [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(ManagerId))]
    public Employee? Manager { get; set; }

    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
