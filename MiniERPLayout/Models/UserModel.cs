namespace MiniERPLayout.Models;

public class UserModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}

public class DashboardStats
{
    public int TotalOrders { get; set; }
    public int OrdersInProgress { get; set; }
    public int WorkOrdersPending { get; set; }
    public int StockAlerts { get; set; }
    public int InvoicesPending { get; set; }
}
