using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

public class GetWorkOrderDetailsHandler : IRequestHandler<GetWorkOrderDetailsQuery, Result<WorkOrderDetailsDto>>
{
    private readonly ApplicationDbContext _context;

    public GetWorkOrderDetailsHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WorkOrderDetailsDto>> Handle(GetWorkOrderDetailsQuery request, CancellationToken cancellationToken)
    {
        var workOrder = await _context.WorkOrders
            .Include(wo => wo.Order)
            .Include(wo => wo.OrderItem)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.ProductMaterials)
                        .ThenInclude(pm => pm.Material)
            .FirstOrDefaultAsync(wo => wo.Id == request.WorkOrderId, cancellationToken);

        if (workOrder == null)
        {
            return Result<WorkOrderDetailsDto>.Failure($"WorkOrder me ID '{request.WorkOrderId}' nuk u gjet.");
        }

        var orderItem = workOrder.OrderItem;
        var product = orderItem?.Product;

        if (orderItem == null || product == null)
        {
            return Result<WorkOrderDetailsDto>.Failure($"Detajet e Product/OrderItem nuk u gjetën për WorkOrder '{workOrder.WorkOrderNumber}'.");
        }

        var qty = orderItem.Quantity;

        var materials = product.ProductMaterials
            .Where(pm => pm.Material != null)
            .Select(pm => new WorkOrderMaterialLineDto
            {
                MaterialId = pm.MaterialId,
                MaterialCode = pm.Material.Code,
                MaterialName = pm.Material.Name,
                Unit = pm.Material.Unit,
                QuantityPerProduct = pm.Quantity,
                TotalQuantity = pm.Quantity * qty,
                Notes = pm.Notes
            })
            .OrderBy(m => m.MaterialCode)
            .ToList();

        var dto = new WorkOrderDetailsDto
        {
            WorkOrderId = workOrder.Id,
            WorkOrderNumber = workOrder.WorkOrderNumber,
            Status = workOrder.Status.ToString(),
            EmployeeId = workOrder.EmployeeId,

            OrderId = workOrder.OrderId,
            OrderNumber = workOrder.Order?.OrderNumber ?? string.Empty,

            OrderItemId = workOrder.OrderItemId,
            OrderItemQuantity = qty,
            OrderItemSpecifications = orderItem.Specifications,

            ProductId = product.Id,
            ProductCode = product.Code,
            ProductName = product.Name,
            ProductWidth = product.Width,
            ProductHeight = product.Height,
            ProductUnit = product.Unit,

            Materials = materials
        };

        return Result<WorkOrderDetailsDto>.Success(dto);
    }
}

