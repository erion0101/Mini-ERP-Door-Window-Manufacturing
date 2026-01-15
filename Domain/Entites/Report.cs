using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;

/// <summary>
/// Represents a generated report in the system.
/// </summary>
public class Report
{
    /// <summary>
    /// Unique identifier for the report (Primary Key).
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Report name or title.
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Report type or category (e.g., "Sales", "Inventory", "Production", "Financial").
    /// </summary>
    [Required]
    [StringLength(100)]
    public string ReportType { get; set; } = string.Empty;

    /// <summary>
    /// Description of what the report contains.
    /// </summary>
    [StringLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// Parameters used to generate the report (stored as JSON).
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? Parameters { get; set; }

    /// <summary>
    /// File path or location where the report is stored (if saved as file).
    /// </summary>
    [StringLength(500)]
    public string? FilePath { get; set; }

    /// <summary>
    /// File format of the report (e.g., "PDF", "Excel", "CSV", "HTML").
    /// </summary>
    [StringLength(50)]
    public string? FileFormat { get; set; }

    /// <summary>
    /// Size of the report file in bytes.
    /// </summary>
    public long? FileSize { get; set; }

    /// <summary>
    /// Date range start for the report data.
    /// </summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>
    /// Date range end for the report data.
    /// </summary>
    public DateTime? DateTo { get; set; }

    /// <summary>
    /// Foreign key to the employee who generated the report.
    /// </summary>
    public Guid? GeneratedByEmployeeId { get; set; }

    /// <summary>
    /// Timestamp when the report was generated.
    /// </summary>
    [Required]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Indicates if the report file still exists.
    /// </summary>
    [Required]
    public bool IsActive { get; set; } = true;

    // Navigation Properties

    /// <summary>
    /// Navigation property to the employee who generated the report.
    /// </summary>
    [ForeignKey(nameof(GeneratedByEmployeeId))]
    public Employee? GeneratedByEmployee { get; set; }
}
