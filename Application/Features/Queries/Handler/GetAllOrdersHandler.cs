using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Infrastruction.dbContext;

namespace Application.Features.Queries.Handler;

/// <summary>
/// Handler për GetAllOrdersQuery.
/// </summary>
public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersQuery, Result<List<OrderDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetAllOrdersHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<OrderDto>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);

        var orderDtos = orders.Select(o => new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            CustomerId = o.CustomerId,
            CustomerName = o.Customer?.Name ?? string.Empty,
            CustomerEmail = o.Customer?.Email,
            EmployeeId = o.EmployeeId,
            EmployeeName = o.Employee != null ? $"{o.Employee.FirstName} {o.Employee.LastName}".Trim() : null,
            OrderDate = o.OrderDate,
            ExpectedDeliveryDate = o.ExpectedDeliveryDate,
            Status = o.Status.ToString(),
            SubTotal = o.SubTotal,
            TaxAmount = o.TaxAmount,
            DiscountAmount = o.DiscountAmount,
            TotalAmount = o.TotalAmount,
            DeliveryAddress = o.DeliveryAddress,
            Notes = o.Notes,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt
        }).ToList();

        return Result<List<OrderDto>>.Success(orderDtos);
    }
}
