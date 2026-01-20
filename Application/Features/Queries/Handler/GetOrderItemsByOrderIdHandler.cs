using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

public class GetOrderItemsByOrderIdHandler : IRequestHandler<GetOrderItemsByOrderIdQuery, Result<List<OrderItemDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetOrderItemsByOrderIdHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<OrderItemDto>>> Handle(GetOrderItemsByOrderIdQuery request, CancellationToken cancellationToken)
    {
        var orderExists = await _context.Orders.AnyAsync(o => o.Id == request.OrderId, cancellationToken);
        if (!orderExists)
        {
            return Result<List<OrderItemDto>>.Failure($"Order me ID '{request.OrderId}' nuk u gjet.");
        }

        var items = await _context.OrderItems
            .Include(oi => oi.Product)
            .Where(oi => oi.OrderId == request.OrderId)
            .OrderBy(oi => oi.CreatedAt)
            .ToListAsync(cancellationToken);

        var workOrders = await _context.WorkOrders
            .Where(wo => wo.OrderId == request.OrderId)
            .ToListAsync(cancellationToken);

        var woByOrderItemId = workOrders.ToDictionary(wo => wo.OrderItemId, wo => wo);

        var dtos = items.Select(oi =>
        {
            woByOrderItemId.TryGetValue(oi.Id, out var wo);
            return new OrderItemDto
            {
                Id = oi.Id,
                OrderId = oi.OrderId,
                ProductId = oi.ProductId,
                ProductCode = oi.Product?.Code ?? string.Empty,
                ProductName = oi.Product?.Name ?? string.Empty,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalAmount = oi.TotalAmount,
                Specifications = oi.Specifications,

                HasWorkOrder = wo != null,
                WorkOrderId = wo?.Id,
                WorkOrderNumber = wo?.WorkOrderNumber,
                WorkOrderStatus = wo?.Status.ToString()
            };
        }).ToList();

        return Result<List<OrderItemDto>>.Success(dtos);
    }
}

