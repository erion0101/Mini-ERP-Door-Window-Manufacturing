using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Entites;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateOrderItemCommand.
/// Shton OrderItem në Order dhe përditëson Order.TotalAmount.
/// </summary>
public class CreateOrderItemHandler : IRequestHandler<CreateOrderItemCommand, Result<CreateOrderItemResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public CreateOrderItemHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateOrderItemResult>> Handle(CreateOrderItemCommand request, CancellationToken cancellationToken)
    {
        // Validim: Kontrollo nëse Order ekziston
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
        {
            return Result<CreateOrderItemResult>.Failure($"Order me ID '{request.OrderId}' nuk u gjet.");
        }

        // Validim: Kontrollo nëse Product ekziston
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            return Result<CreateOrderItemResult>.Failure($"Product me ID '{request.ProductId}' nuk u gjet.");
        }

        // Validim: Quantity duhet të jetë > 0
        if (request.Quantity <= 0)
        {
            return Result<CreateOrderItemResult>.Failure($"Quantity duhet të jetë më e madhe se 0.");
        }

        // Validim: DiscountPercentage duhet të jetë midis 0 dhe 100
        var discountPercentage = request.DiscountPercentage ?? 0;
        if (discountPercentage < 0 || discountPercentage > 100)
        {
            return Result<CreateOrderItemResult>.Failure($"DiscountPercentage duhet të jetë midis 0 dhe 100.");
        }

        // Llogarit çmimet
        var unitPrice = product.Price;
        var discountAmount = unitPrice * (discountPercentage / 100);
        var priceAfterDiscount = unitPrice - discountAmount;
        var totalAmount = priceAfterDiscount * request.Quantity;

        // Krijo OrderItem
        var orderItem = new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = request.OrderId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            UnitPrice = unitPrice,
            DiscountPercentage = discountPercentage,
            TotalAmount = totalAmount,
            Specifications = request.Specifications,
            CreatedAt = DateTime.UtcNow
        };

        await _context.OrderItems.AddAsync(orderItem, cancellationToken);

        // Përditëso Order totals (re-llogarit SubTotal, TotalAmount)
        var orderItems = await _context.OrderItems
            .Where(oi => oi.OrderId == request.OrderId)
            .ToListAsync(cancellationToken);

        order.SubTotal = orderItems.Sum(oi => oi.TotalAmount);
        order.TotalAmount = order.SubTotal + order.TaxAmount - order.DiscountAmount;
        order.UpdatedAt = DateTime.UtcNow;

        _context.Orders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "OrderItem",
            entityId: orderItem.Id.ToString(),
            action: "Create",
            description: $"OrderItem u shtua në Order '{order.OrderNumber}'. Product: {product.Name}, Quantity: {request.Quantity}",
            newValues: new
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                OrderNumber = order.OrderNumber,
                ProductId = orderItem.ProductId,
                ProductName = product.Name,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice,
                TotalAmount = orderItem.TotalAmount
            },
            cancellationToken: cancellationToken);

        var result = new CreateOrderItemResult(
            OrderItemId: orderItem.Id,
            OrderId: orderItem.OrderId,
            ProductId: orderItem.ProductId,
            Quantity: orderItem.Quantity,
            UnitPrice: orderItem.UnitPrice,
            TotalAmount: orderItem.TotalAmount,
            Message: $"OrderItem u shtua me sukses në Order '{order.OrderNumber}'. Product: {product.Name}, Quantity: {request.Quantity}, Total: {totalAmount:F2}"
        );

        return Result<CreateOrderItemResult>.Success(result);
    }
}
