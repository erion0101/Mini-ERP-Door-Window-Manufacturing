namespace MiniERPLayout.Models;

// DTOs për API responses
public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public Guid RoleId { get; set; }
}

public class CreateRoleRequest
{
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CreateRoleResponse
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public CreateRoleResultDto? Value { get; set; }
}

public class CreateRoleResultDto
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class ApiResult<T>
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public T? Value { get; set; }
}

public class AuthResultDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
}

public class MaterialDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryCodePrefix { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal? PurchasePrice { get; set; }
    public decimal StockQuantity { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public string? Supplier { get; set; }
    public string? StorageLocation { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateOrderRequest
{
    public Guid CustomerId { get; set; }
    public Guid? EmployeeId { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? Notes { get; set; }
}

public class CreateOrderResultDto
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class UserDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public decimal? Salary { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class UpdateUserRoleRequest
{
    public Guid UserId { get; set; }
    public Guid NewRoleId { get; set; }
}

public class OrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public Guid? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class OrderItemDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Specifications { get; set; }

    public bool HasWorkOrder { get; set; }
    public Guid? WorkOrderId { get; set; }
    public string? WorkOrderNumber { get; set; }
    public string? WorkOrderStatus { get; set; }
}

public class CreateCustomerRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? CompanyName { get; set; }
}

public class CreateCustomerResultDto
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public int Category { get; set; } // 1 = Door, 2 = Window (matches ProductCategory enum)
    public decimal Width { get; set; }
    public decimal Height { get; set; }
    public string? Description { get; set; }
    public int? GlassType { get; set; } // 1 = Single, 2 = Double, 3 = Triple (matches GlassType enum)
    public List<Guid> MaterialIds { get; set; } = new();
}

public class CreateProductResultDto
{
    public Guid ProductId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int MaterialsCount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class CreateOrderItemRequest
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal DiscountPercentage { get; set; }
    public string? Specifications { get; set; }
}

public class CreateOrderItemResultDto
{
    public Guid OrderItemId { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class CreateWorkOrderRequest
{
    public Guid OrderItemId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid? EmployeeId { get; set; }
    public int Priority { get; set; } = 2;
    public string? Notes { get; set; }
}

public class CreateWorkOrderResultDto
{
    public Guid WorkOrderId { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public Guid OrderItemId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class AddedProduct
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
}

public class CreateMaterialRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string? Description { get; set; }
    public string Unit { get; set; } = "Piece";
    public decimal? PurchasePrice { get; set; }
    public decimal StockQuantity { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public string? Supplier { get; set; }
    public string? StorageLocation { get; set; }
}

public class CreateMaterialResultDto
{
    public Guid MaterialId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class UpdateMaterialRequest
{
    public Guid MaterialId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Unit { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public string? Supplier { get; set; }
    public string? StorageLocation { get; set; }
    public bool? IsActive { get; set; }
}

public class UpdateMaterialResultDto
{
    public Guid MaterialId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class CreateStockTransactionRequest
{
    public Guid MaterialId { get; set; }
    public int TransactionType { get; set; } // 1 = In, 2 = Out
    public decimal Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? Reason { get; set; }
    public string? ReferenceDocument { get; set; }
    public string? Notes { get; set; }
}

public class CreateStockTransactionResultDto
{
    public Guid TransactionId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class ApproveOrderRequest
{
    public Guid OrderId { get; set; }
}

public class ApproveOrderResultDto
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class WorkOrderDto
{
    public Guid Id { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid OrderItemId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductCode { get; set; }
    public string Status { get; set; } = string.Empty;
    public int Priority { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? ExpectedCompletionDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public decimal? ActualHours { get; set; }
    public string? Notes { get; set; }
}

public class StartWorkOrderRequest
{
    public Guid WorkOrderId { get; set; }
    public Guid? EmployeeId { get; set; }
}

public class StartWorkOrderResultDto
{
    public Guid WorkOrderId { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public int MaterialsConsumedCount { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class UpdateWorkOrderRequest
{
    public Guid WorkOrderId { get; set; }
    public int? Status { get; set; } // WorkOrderStatus enum (1=Pending,2=InProgress,3=Done) - Worker përdor zakonisht 3 (Done)
    public decimal? ActualHours { get; set; }
    public string? Notes { get; set; }
}

public class UpdateWorkOrderResultDto
{
    public Guid WorkOrderId { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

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
    public decimal QuantityPerProduct { get; set; }
    public decimal TotalQuantity { get; set; }
    public string? Notes { get; set; }
}

public class GenerateInvoiceRequest
{
    public Guid OrderId { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Notes { get; set; }
}

public class GenerateInvoiceResultDto
{
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class InvoiceDto
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class InvoiceDetailsDto
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }

    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public string? CustomerAddress { get; set; }

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public List<InvoiceLineDto> Lines { get; set; } = new();
}

public class InvoiceLineDto
{
    public int LineNo { get; set; }
    public string Item { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
}

public class AuditLogDto
{
    public Guid Id { get; set; }
    public Guid? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public string? EmployeeEmail { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime Timestamp { get; set; }
}
