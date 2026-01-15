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
/// Handler për StartWorkOrderCommand.
/// Kur WorkOrder fillon (Status = InProgress):
/// - Materialet konsumohen nga stoku
/// - StockTransactions krijohen (OUT, MaterialId, WorkOrderId)
/// - WorkOrder.StartDate vendoset
/// </summary>
public class StartWorkOrderHandler : IRequestHandler<StartWorkOrderCommand, Result<StartWorkOrderResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public StartWorkOrderHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<StartWorkOrderResult>> Handle(StartWorkOrderCommand request, CancellationToken cancellationToken)
    {
        // Load WorkOrder me OrderItem → Product → ProductMaterials
        var workOrder = await _context.WorkOrders
            .Include(wo => wo.OrderItem)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.ProductMaterials)
                        .ThenInclude(pm => pm.Material)
            .FirstOrDefaultAsync(wo => wo.Id == request.WorkOrderId, cancellationToken);

        if (workOrder == null)
        {
            return Result<StartWorkOrderResult>.Failure($"WorkOrder me ID '{request.WorkOrderId}' nuk u gjet.");
        }

        // Validim: WorkOrder duhet të jetë në status Pending
        if (workOrder.Status != WorkOrderStatus.Pending)
        {
            return Result<StartWorkOrderResult>.Failure(
                $"WorkOrder '{workOrder.WorkOrderNumber}' nuk mund të fillojë. Status aktual: {workOrder.Status}. Duhet të jetë Pending.");
        }

        var product = workOrder.OrderItem.Product;
        if (product == null)
        {
            return Result<StartWorkOrderResult>.Failure(
                $"Product nuk u gjet për OrderItem '{workOrder.OrderItemId}'.");
        }

        // Validim: Kontrollo stok disponues për të gjitha materialet
        var materialStockIssues = new List<string>();
        foreach (var productMaterial in product.ProductMaterials)
        {
            if (productMaterial.Material == null)
            {
                materialStockIssues.Add($"Material me ID '{productMaterial.MaterialId}' nuk u gjet.");
                continue;
            }

            var material = productMaterial.Material;
            if (material.StockQuantity < productMaterial.Quantity)
            {
                materialStockIssues.Add(
                    $"Material '{material.Name}' (Code: {material.Code}) nuk ka stok të mjaftueshëm. " +
                    $"Stok i disponueshëm: {material.StockQuantity}, E nevojshme: {productMaterial.Quantity} {material.Unit}");
            }
        }

        if (materialStockIssues.Any())
        {
            return Result<StartWorkOrderResult>.Failure(
                $"Nuk ka stok të mjaftueshëm për WorkOrder '{workOrder.WorkOrderNumber}':\n{string.Join("\n", materialStockIssues)}");
        }

        // Konsumo materialet dhe krijo StockTransactions
        int materialsConsumedCount = 0;
        foreach (var productMaterial in product.ProductMaterials)
        {
            var material = productMaterial.Material!;

            // Redukto stok
            material.StockQuantity -= productMaterial.Quantity;
            material.UpdatedAt = DateTime.UtcNow;
            _context.Materials.Update(material);

            // Krijo StockTransaction (OUT - dalje nga stoku për prodhim)
            var transactionNumber = $"MAT-OUT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            var stockTransaction = new StockTransaction
            {
                Id = Guid.NewGuid(),
                TransactionNumber = transactionNumber,
                TransactionType = StockTransactionType.Out,
                MaterialId = material.Id,
                WorkOrderId = workOrder.Id, // ✅ Link me WorkOrder
                Quantity = productMaterial.Quantity,
                UnitPrice = material.PurchasePrice,
                TotalAmount = material.PurchasePrice.HasValue 
                    ? material.PurchasePrice.Value * productMaterial.Quantity 
                    : null,
                TransactionDate = DateTime.UtcNow,
                Reason = "Production Usage - WorkOrder Started",
                ReferenceDocument = workOrder.WorkOrderNumber,
                Notes = $"Material përdorur për WorkOrder '{workOrder.WorkOrderNumber}' (Product: {product.Name}, Code: {product.Code}). Quantity: {productMaterial.Quantity} {material.Unit}",
                EmployeeId = request.EmployeeId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.StockTransactions.AddAsync(stockTransaction, cancellationToken);
            materialsConsumedCount++;
        }

        // Përditëso WorkOrder
        var oldStatus = workOrder.Status;
        workOrder.Status = WorkOrderStatus.InProgress;
        workOrder.StartDate = DateTime.UtcNow;
        workOrder.UpdatedAt = DateTime.UtcNow;
        _context.WorkOrders.Update(workOrder);

        await _context.SaveChangesAsync(cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "WorkOrder",
            entityId: workOrder.Id.ToString(),
            action: "Update",
            description: $"WorkOrder '{workOrder.WorkOrderNumber}' u fillua. Status u ndryshua nga '{oldStatus}' në '{WorkOrderStatus.InProgress}'. {materialsConsumedCount} materiale u konsumuan nga stoku për Product '{product.Name}'",
            oldValues: new
            {
                Status = oldStatus.ToString(),
                StartDate = (DateTime?)null
            },
            newValues: new
            {
                Status = WorkOrderStatus.InProgress.ToString(),
                StartDate = workOrder.StartDate,
                MaterialsConsumedCount = materialsConsumedCount
            },
            cancellationToken: cancellationToken);

        var result = new StartWorkOrderResult(
            WorkOrderId: workOrder.Id,
            WorkOrderNumber: workOrder.WorkOrderNumber,
            MaterialsConsumedCount: materialsConsumedCount,
            Message: $"WorkOrder '{workOrder.WorkOrderNumber}' u fillua me sukses. {materialsConsumedCount} materiale u konsumuan nga stoku."
        );

        return Result<StartWorkOrderResult>.Success(result);
    }
}
