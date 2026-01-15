using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;

/// <summary>
/// Represents an audit log entry for tracking system activities and changes.
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Unique identifier for the audit log entry (Primary Key).
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Foreign key to the employee who performed the action (if applicable).
    /// </summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>
    /// Name of the entity or table that was affected.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// Primary key value of the affected entity.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EntityId { get; set; } = string.Empty;

    /// <summary>
    /// Type of action performed (e.g., "Create", "Update", "Delete", "View").
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Description of what was changed or performed.
    /// </summary>
    [StringLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// JSON representation of the old values (for updates/deletes).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? OldValues { get; set; }

    /// <summary>
    /// JSON representation of the new values (for creates/updates).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? NewValues { get; set; }

    /// <summary>
    /// IP address of the client who performed the action.
    /// </summary>
    [StringLength(50)]
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent or browser information.
    /// </summary>
    [StringLength(500)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// Timestamp when the action occurred.
    /// </summary>
    [Required]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation Properties

    /// <summary>
    /// Navigation property to the employee who performed the action.
    /// </summary>
    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }
}
