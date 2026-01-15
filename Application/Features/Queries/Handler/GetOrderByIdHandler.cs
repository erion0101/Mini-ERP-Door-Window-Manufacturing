using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Infrastruction.dbContext;

namespace Application.Features.Queries.Handler;

/// <summary>
/// Handler për GetOrderByIdQuery.
/// </summary>
public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    private readonly ApplicationDbContext _context;

    public GetOrderByIdHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
        {
            return Result<OrderDto>.Failure($"Order me ID '{request.OrderId}' nuk u gjet.");
        }

        var orderDto = new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.Name ?? string.Empty,
            CustomerEmail = order.Customer?.Email,
            EmployeeId = order.EmployeeId,
            EmployeeName = order.Employee != null ? $"{order.Employee.FirstName} {order.Employee.LastName}".Trim() : null,
            OrderDate = order.OrderDate,
            ExpectedDeliveryDate = order.ExpectedDeliveryDate,
            Status = order.Status.ToString(),
            SubTotal = order.SubTotal,
            TaxAmount = order.TaxAmount,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            DeliveryAddress = order.DeliveryAddress,
            Notes = order.Notes,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };

        return Result<OrderDto>.Success(orderDto);
    }
}
