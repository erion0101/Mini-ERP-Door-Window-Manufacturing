using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Entites;
using Domain.Enum;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateOrderCommand.
/// Krijo Order me OrderNumber të gjeneruar automatikisht.
/// Order fillon me Status = Created dhe TotalAmount = 0 (do të përditësohet kur shtohen OrderItems).
/// </summary>
public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<CreateOrderResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IAuditLogService _auditLogService;

    public CreateOrderHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IAuditLogService auditLogService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateOrderResult>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Validim: Kontrollo nëse Customer ekziston
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (customer == null)
        {
            return Result<CreateOrderResult>.Failure($"Customer me ID '{request.CustomerId}' nuk u gjet.");
        }

        // Merr EmployeeId nga token nëse nuk është dhënë
        Guid? employeeId = request.EmployeeId;
        if (!employeeId.HasValue)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                employeeId = userId;
            }
        }

        // Validim: Kontrollo Employee nëse është dhënë
        if (employeeId.HasValue)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeId.Value, cancellationToken);

            if (employee == null)
            {
                return Result<CreateOrderResult>.Failure($"Employee me ID '{employeeId.Value}' nuk u gjet.");
            }
        }

        // Gjenero OrderNumber (format: ORD-YYYYMMDD-XXX)
        var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = orderNumber,
            CustomerId = request.CustomerId,
            EmployeeId = employeeId,
            OrderDate = DateTime.UtcNow,
            ExpectedDeliveryDate = request.ExpectedDeliveryDate,
            Status = OrderStatus.Created,
            SubTotal = 0, // Do të përditësohet kur shtohen OrderItems
            TaxAmount = request.TaxAmount,
            DiscountAmount = request.DiscountAmount,
            TotalAmount = 0, // Do të përditësohet kur shtohen OrderItems
            DeliveryAddress = request.DeliveryAddress,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "Order",
            entityId: order.Id.ToString(),
            action: "Create",
            description: $"Order '{order.OrderNumber}' u krijua për Customer '{customer.Name}'",
            newValues: new
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                CustomerName = customer.Name,
                Status = order.Status.ToString(),
                OrderDate = order.OrderDate
            },
            cancellationToken: cancellationToken);

        return Result<CreateOrderResult>.Success(new CreateOrderResult(
            OrderId: order.Id,
            OrderNumber: order.OrderNumber,
            TotalAmount: order.TotalAmount,
            Message: $"Order '{order.OrderNumber}' u krijua me sukses."
        ));
    }
}
