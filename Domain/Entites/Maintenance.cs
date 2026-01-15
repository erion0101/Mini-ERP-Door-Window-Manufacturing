using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;

/// <summary>
/// Represents maintenance records for equipment, machinery, or facilities.
/// </summary>
public class Maintenance
{
    /// <summary>
    /// Unique identifier for the maintenance record (Primary Key).
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Maintenance reference number or code.
    /// </summary>
    [Required]
    [StringLength(50)]
    public string MaintenanceNumber { get; set; } = string.Empty;

    /// <summary>
    /// Name or identifier of the equipment/machinery being maintained.
    /// </summary>
    [Required]
    [StringLength(200)]
    public string EquipmentName { get; set; } = string.Empty;

    /// <summary>
    /// Category or type of equipment (e.g., "CNC Machine", "Saw", "Drill", "HVAC").
    /// </summary>
    [StringLength(100)]
    public string? EquipmentCategory { get; set; }

    /// <summary>
    /// Maintenance type (e.g., "Preventive", "Corrective", "Scheduled", "Emergency").
    /// </summary>
    [Required]
    [StringLength(50)]
    public string MaintenanceType { get; set; } = string.Empty;

    /// <summary>
    /// Date when maintenance was scheduled or performed.
    /// </summary>
    [Required]
    public DateTime MaintenanceDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date when maintenance was completed.
    /// </summary>
    public DateTime? CompletionDate { get; set; }

    /// <summary>
    /// Foreign key to the employee who performed the maintenance.
    /// </summary>
    public Guid? AssignedEmployeeId { get; set; }

    /// <summary>
    /// Foreign key to the department responsible for the equipment.
    /// </summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>
    /// Description of the maintenance work performed or required.
    /// </summary>
    [StringLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// Cost of the maintenance.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Cost { get; set; }

    /// <summary>
    /// Status of the maintenance (e.g., "Scheduled", "In Progress", "Completed", "Cancelled").
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Scheduled";

    /// <summary>
    /// Next scheduled maintenance date (for preventive maintenance).
    /// </summary>
    public DateTime? NextMaintenanceDate { get; set; }

    /// <summary>
    /// Additional notes or observations.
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
    /// Navigation property to the assigned employee.
    /// </summary>
    [ForeignKey(nameof(AssignedEmployeeId))]
    public Employee? AssignedEmployee { get; set; }

    /// <summary>
    /// Navigation property to the department.
    /// </summary>
    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; set; }
}
