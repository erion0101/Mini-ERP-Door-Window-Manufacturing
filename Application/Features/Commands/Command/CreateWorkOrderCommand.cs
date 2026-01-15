using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijimin e një WorkOrder për një OrderItem.
/// WorkOrderNumber gjenerohet automatikisht.
/// WorkOrder fillon me Status = Pending (materialet konsumohen kur StartWorkOrder quhet).
/// </summary>
public record CreateWorkOrderCommand(
    Guid OrderItemId,
    Guid DepartmentId,
    Guid? EmployeeId = null,
    int Priority = 2, // 1=Low, 2=Medium, 3=High, 4=Urgent
    DateTime? ExpectedCompletionDate = null,
    string? Description = null,
    decimal? EstimatedHours = null,
    string? Notes = null
) : IRequest<Result<CreateWorkOrderResult>>;
