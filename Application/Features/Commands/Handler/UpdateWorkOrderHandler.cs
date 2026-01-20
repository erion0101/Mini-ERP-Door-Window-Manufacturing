using Application.DTOs;
using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Application.Services.IService;
using Domain.Enum;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.Handler;

public class UpdateWorkOrderHandler : IRequestHandler<UpdateWorkOrderCommand, Result<UpdateWorkOrderResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public UpdateWorkOrderHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<UpdateWorkOrderResult>> Handle(UpdateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var workOrder = await _context.WorkOrders
            .FirstOrDefaultAsync(wo => wo.Id == request.WorkOrderId, cancellationToken);

        if (workOrder == null)
        {
            return Result<UpdateWorkOrderResult>.Failure($"WorkOrder me ID '{request.WorkOrderId}' nuk u gjet.");
        }

        var oldStatus = workOrder.Status;
        var oldNotes = workOrder.Notes;
        var oldActualHours = workOrder.ActualHours;
        var oldCompletionDate = workOrder.CompletionDate;

        // Përditëso fields (opsionale)
        if (request.ActualHours.HasValue)
        {
            if (request.ActualHours.Value < 0)
            {
                return Result<UpdateWorkOrderResult>.Failure("ActualHours nuk mund të jetë negative.");
            }
            workOrder.ActualHours = request.ActualHours.Value;
        }

        if (request.Notes != null)
        {
            workOrder.Notes = request.Notes;
        }

        // Përditëso status vetëm për tranzicione të lejuara:
        // InProgress -> Done (ose Done -> Done)
        if (request.Status.HasValue)
        {
            var desired = request.Status.Value;

            if (desired == WorkOrderStatus.Pending)
            {
                return Result<UpdateWorkOrderResult>.Failure("Status nuk mund të kthehet në Pending.");
            }

            // Pending status can only be started by Manager (StartWorkOrder).
            // Worker is allowed to update notes/hours while Pending, but NOT change status.
            if (workOrder.Status == WorkOrderStatus.Pending)
            {
                return Result<UpdateWorkOrderResult>.Failure(
                    $"WorkOrder '{workOrder.WorkOrderNumber}' është Pending. Vetëm Manager mund ta fillojë (Start). Worker mund të përditësojë vetëm Notes/ActualHours.");
            }

            if (workOrder.Status == WorkOrderStatus.InProgress && desired == WorkOrderStatus.Done)
            {
                workOrder.Status = WorkOrderStatus.Done;
                workOrder.CompletionDate ??= DateTime.UtcNow;
            }
            else if (workOrder.Status == WorkOrderStatus.Done && desired == WorkOrderStatus.Done)
            {
                // no-op
            }
            else if (workOrder.Status == WorkOrderStatus.InProgress && desired == WorkOrderStatus.InProgress)
            {
                // no-op
            }
            else
            {
                return Result<UpdateWorkOrderResult>.Failure(
                    $"Tranzicioni i statusit nuk lejohet: '{workOrder.Status}' -> '{desired}'.");
            }
        }

        workOrder.UpdatedAt = DateTime.UtcNow;
        _context.WorkOrders.Update(workOrder);
        await _context.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogActionAsync(
            entityName: "WorkOrder",
            entityId: workOrder.Id.ToString(),
            action: "Update",
            description: $"WorkOrder '{workOrder.WorkOrderNumber}' u përditësua nga Worker.",
            oldValues: new
            {
                Status = oldStatus.ToString(),
                Notes = oldNotes,
                ActualHours = oldActualHours,
                CompletionDate = oldCompletionDate
            },
            newValues: new
            {
                Status = workOrder.Status.ToString(),
                Notes = workOrder.Notes,
                ActualHours = workOrder.ActualHours,
                CompletionDate = workOrder.CompletionDate
            },
            cancellationToken: cancellationToken
        );

        var result = new UpdateWorkOrderResult(
            WorkOrderId: workOrder.Id,
            WorkOrderNumber: workOrder.WorkOrderNumber,
            OldStatus: oldStatus.ToString(),
            NewStatus: workOrder.Status.ToString(),
            Message: $"WorkOrder '{workOrder.WorkOrderNumber}' u përditësua me sukses."
        );

        return Result<UpdateWorkOrderResult>.Success(result);
    }
}

