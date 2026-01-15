using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Entites;
using Domain.Enum;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateWorkOrderCommand.
/// Krijo WorkOrder me WorkOrderNumber të gjeneruar automatikisht.
/// WorkOrder fillon me Status = Pending (materialet NUK konsumohen këtu).
/// Materialet konsumohen kur StartWorkOrder quhet.
/// </summary>
public class CreateWorkOrderHandler : IRequestHandler<CreateWorkOrderCommand, Result<CreateWorkOrderResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public CreateWorkOrderHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateWorkOrderResult>> Handle(CreateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        // Validim: Kontrollo nëse OrderItem ekziston
        var orderItem = await _context.OrderItems
            .Include(oi => oi.Order)
            .FirstOrDefaultAsync(oi => oi.Id == request.OrderItemId, cancellationToken);

        if (orderItem == null)
        {
            return Result<CreateWorkOrderResult>.Failure($"OrderItem me ID '{request.OrderItemId}' nuk u gjet.");
        }

        // Validim: Kontrollo nëse WorkOrder tashmë ekziston për këtë OrderItem (1:1 relationship)
        var existingWorkOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(wo => wo.OrderItemId == request.OrderItemId, cancellationToken);

        if (existingWorkOrder != null)
        {
            return Result<CreateWorkOrderResult>.Failure(
                $"WorkOrder tashmë ekziston për OrderItem '{request.OrderItemId}'. WorkOrder: '{existingWorkOrder.WorkOrderNumber}'");
        }

        // Validim: Kontrollo Department
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == request.DepartmentId, cancellationToken);

        if (department == null)
        {
            return Result<CreateWorkOrderResult>.Failure($"Department me ID '{request.DepartmentId}' nuk u gjet.");
        }

        // Validim: Kontrollo Employee nëse është dhënë
        if (request.EmployeeId.HasValue)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId.Value, cancellationToken);

            if (employee == null)
            {
                return Result<CreateWorkOrderResult>.Failure($"Employee me ID '{request.EmployeeId.Value}' nuk u gjet.");
            }
        }

        // Validim: Priority duhet të jetë midis 1 dhe 4
        if (request.Priority < 1 || request.Priority > 4)
        {
            return Result<CreateWorkOrderResult>.Failure($"Priority duhet të jetë midis 1 (Low) dhe 4 (Urgent).");
        }

        // Gjenero WorkOrderNumber (format: WO-YYYYMMDD-XXX)
        var workOrderNumber = $"WO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            WorkOrderNumber = workOrderNumber,
            OrderId = orderItem.OrderId,
            OrderItemId = request.OrderItemId,
            DepartmentId = request.DepartmentId,
            EmployeeId = request.EmployeeId,
            Status = WorkOrderStatus.Pending,
            CreatedDate = DateTime.UtcNow,
            ExpectedCompletionDate = request.ExpectedCompletionDate,
            Priority = request.Priority,
            Description = request.Description,
            EstimatedHours = request.EstimatedHours,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _context.WorkOrders.AddAsync(workOrder, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "WorkOrder",
            entityId: workOrder.Id.ToString(),
            action: "Create",
            description: $"WorkOrder '{workOrder.WorkOrderNumber}' u krijua për OrderItem. Order: {orderItem.Order.OrderNumber}, Status: Pending",
            newValues: new
            {
                Id = workOrder.Id,
                WorkOrderNumber = workOrder.WorkOrderNumber,
                OrderId = workOrder.OrderId,
                OrderItemId = workOrder.OrderItemId,
                DepartmentId = workOrder.DepartmentId,
                Status = workOrder.Status.ToString(),
                Priority = workOrder.Priority
            },
            cancellationToken: cancellationToken);

        var result = new CreateWorkOrderResult(
            WorkOrderId: workOrder.Id,
            WorkOrderNumber: workOrder.WorkOrderNumber,
            OrderId: workOrder.OrderId,
            OrderItemId: workOrder.OrderItemId,
            Message: $"WorkOrder '{workOrder.WorkOrderNumber}' u krijua me sukses për OrderItem. Status: Pending (materialet do të konsumohen kur StartWorkOrder quhet)."
        );

        return Result<CreateWorkOrderResult>.Success(result);
    }
}
