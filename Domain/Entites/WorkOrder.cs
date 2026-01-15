using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enum;

namespace Domain.Entites;

public class WorkOrder
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    [StringLength(50)]
    public string WorkOrderNumber { get; set; } = string.Empty;
    [Required]
    public Guid OrderId { get; set; }

    /// <summary>
    /// Foreign key to the OrderItem that this WorkOrder is producing.
    /// Each WorkOrder produces one OrderItem (1:1 relationship).
    /// </summary>
    [Required]
    public Guid OrderItemId { get; set; }

    /// <summary>
    /// Foreign key to the department responsible for this work order.
    /// </summary>
    [Required]
    public Guid DepartmentId { get; set; }

    /// <summary>
    /// Foreign key to the employee assigned to this work order.
    /// </summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>
    /// Current status of the work order.
    /// </summary>
    [Required]
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Pending;

    /// <summary>
    /// Date when the work order was created.
    /// </summary>
    [Required]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date when work started.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Expected completion date.
    /// </summary>
    public DateTime? ExpectedCompletionDate { get; set; }

    /// <summary>
    /// Actual completion date.
    /// </summary>
    public DateTime? CompletionDate { get; set; }

    /// <summary>
    /// Priority level (1 = Low, 2 = Medium, 3 = High, 4 = Urgent).
    /// </summary>
    [Required]
    public int Priority { get; set; } = 2;

    /// <summary>
    /// Description of the work to be performed.
    /// </summary>
    [StringLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// Estimated hours required to complete the work.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedHours { get; set; }

    /// <summary>
    /// Actual hours spent on the work.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? ActualHours { get; set; }

    /// <summary>
    /// Additional notes or instructions.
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
    /// Navigation property to the OrderItem being produced.
    /// </summary>
    [ForeignKey(nameof(OrderItemId))]
    public OrderItem OrderItem { get; set; } = null!;

    /// <summary>
    /// Navigation property to the department.
    /// </summary>
    [ForeignKey(nameof(DepartmentId))]
    public Department Department { get; set; } = null!;

    /// <summary>
    /// Navigation property to the assigned employee.
    /// </summary>
    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }
}
