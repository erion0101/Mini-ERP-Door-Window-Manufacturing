using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

public class GetMyWorkOrdersHandler : IRequestHandler<GetMyWorkOrdersQuery, Result<List<WorkOrderDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetMyWorkOrdersHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<WorkOrderDto>>> Handle(GetMyWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var workOrders = await _context.WorkOrders
            .Where(wo => wo.EmployeeId == request.EmployeeId)
            .Include(wo => wo.Order)
            .Include(wo => wo.OrderItem)
                .ThenInclude(oi => oi.Product)
            .OrderByDescending(wo => wo.CreatedDate)
            .ToListAsync(cancellationToken);

        var dtos = workOrders.Select(wo => new WorkOrderDto
        {
            Id = wo.Id,
            WorkOrderNumber = wo.WorkOrderNumber,
            OrderId = wo.OrderId,
            OrderNumber = wo.Order?.OrderNumber ?? string.Empty,
            OrderItemId = wo.OrderItemId,
            ProductName = wo.OrderItem?.Product?.Name ?? string.Empty,
            ProductCode = wo.OrderItem?.Product?.Code,
            Status = wo.Status.ToString(),
            Priority = wo.Priority,
            CreatedDate = wo.CreatedDate,
            StartDate = wo.StartDate,
            ExpectedCompletionDate = wo.ExpectedCompletionDate,
            CompletionDate = wo.CompletionDate,
            ActualHours = wo.ActualHours,
            Notes = wo.Notes
        }).ToList();

        return Result<List<WorkOrderDto>>.Success(dtos);
    }
}

