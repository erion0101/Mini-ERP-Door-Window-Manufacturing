namespace Application.DTOs;

public class WorkOrderDetailsDto
{
    public Guid WorkOrderId { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }

    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;

    public Guid OrderItemId { get; set; }
    public decimal OrderItemQuantity { get; set; }
    public string? OrderItemSpecifications { get; set; }

    public Guid ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal? ProductWidth { get; set; }
    public decimal? ProductHeight { get; set; }
    public string? ProductUnit { get; set; }

    public List<WorkOrderMaterialLineDto> Materials { get; set; } = new();
}

public class WorkOrderMaterialLineDto
{
    public Guid MaterialId { get; set; }
    public string MaterialCode { get; set; } = string.Empty;
    public string MaterialName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Quantity required per 1 unit of the product.
    /// </summary>
    public decimal QuantityPerProduct { get; set; }

    /// <summary>
    /// Total quantity required for this work order (QuantityPerProduct * OrderItemQuantity).
    /// </summary>
    public decimal TotalQuantity { get; set; }

    public string? Notes { get; set; }
}

