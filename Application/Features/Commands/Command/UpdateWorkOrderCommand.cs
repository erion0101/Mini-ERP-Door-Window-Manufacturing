using System;
using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Enum;
using MediatR;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për përditësimin e WorkOrder nga Worker (p.sh. Notes/ActualHours dhe opsionalisht status -> Done).
/// </summary>
public record UpdateWorkOrderCommand(
    Guid WorkOrderId,
    WorkOrderStatus? Status = null,
    decimal? ActualHours = null,
    string? Notes = null
) : IRequest<Result<UpdateWorkOrderResult>>;

