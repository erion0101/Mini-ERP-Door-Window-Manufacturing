using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entites;

/// <summary>
/// Kategoria e materialit - tabelë e veçantë për organizim më të mirë.
/// </summary>
public class MaterialCategory
{
    /// <summary>
    /// Unique identifier për kategorinë (Primary Key).
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Emri i kategorisë (p.sh. "Glass", "Handle", "Alumini").
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Prefix për Code (p.sh. "GLASS", "HANDLE", "ALUMINI").
    /// </summary>
    [Required]
    [StringLength(50)]
    public string CodePrefix { get; set; } = string.Empty;

    /// <summary>
    /// Përshkrim i kategorisë.
    /// </summary>
    [StringLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the category is currently active.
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
    /// Collection of materials in this category.
    /// </summary>
    public ICollection<Material> Materials { get; set; } = new List<Material>();
}
