namespace Domain.Enum;

/// <summary>
/// Represents the status of an order in the manufacturing process.
/// </summary>
public enum OrderStatus
{
    Created = 1,

    Approved = 2,

    InProduction = 3,

    Delivered = 4,

    Closed = 5
}
