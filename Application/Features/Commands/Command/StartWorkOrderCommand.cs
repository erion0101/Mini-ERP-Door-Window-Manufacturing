using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për fillimin e WorkOrder (Status = InProgress).
/// Kur WorkOrder fillon, materialet konsumohen nga stoku dhe krijohen StockTransactions.
/// </summary>
public record StartWorkOrderCommand(
    Guid WorkOrderId,
    Guid? EmployeeId = null // Employee që fillon WorkOrder
) : IRequest<Result<StartWorkOrderResult>>;
