using Application.DTOs;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IService;
using Domain.Enum;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.Handler;

public class ApproveOrderHandler : IRequestHandler<ApproveOrderCommand, Result<ApproveOrderResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public ApproveOrderHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<ApproveOrderResult>> Handle(ApproveOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
        {
            return Result<ApproveOrderResult>.Failure($"Order me ID '{request.OrderId}' nuk u gjet.");
        }

        if (order.Status != OrderStatus.Created)
        {
            return Result<ApproveOrderResult>.Failure(
                $"Order '{order.OrderNumber}' nuk mund të aprovohet. Status aktual: {order.Status}. Duhet të jetë Created.");
        }

        var oldStatus = order.Status;
        order.Status = OrderStatus.Approved;
        order.UpdatedAt = DateTime.UtcNow;
        _context.Orders.Update(order);

        await _context.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogActionAsync(
            entityName: "Order",
            entityId: order.Id.ToString(),
            action: "Update",
            description: $"Order '{order.OrderNumber}' u aprovua. Status u ndryshua nga '{oldStatus}' në '{OrderStatus.Approved}'.",
            oldValues: new { Status = oldStatus.ToString() },
            newValues: new { Status = OrderStatus.Approved.ToString() },
            cancellationToken: cancellationToken
        );

        var result = new ApproveOrderResult(
            OrderId: order.Id,
            OrderNumber: order.OrderNumber,
            Status: order.Status.ToString(),
            Message: $"Order '{order.OrderNumber}' u aprovua me sukses."
        );

        return Result<ApproveOrderResult>.Success(result);
    }
}

