using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using Application.Services.IService;
using Domain.Entites;
using Domain.Enum;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Application.Features.Commands.Handler;

public class CreateStockTransactionHandler : IRequestHandler<CreateStockTransactionCommand, Result<CreateStockTransactionResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateStockTransactionHandler(
        ApplicationDbContext context,
        IAuditLogService auditLogService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _auditLogService = auditLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<CreateStockTransactionResult>> Handle(CreateStockTransactionCommand request, CancellationToken cancellationToken)
    {
        // Merr Material ekzistues
        var material = await _context.Materials
            .FirstOrDefaultAsync(m => m.Id == request.MaterialId, cancellationToken);
        
        if (material == null)
        {
            return Result<CreateStockTransactionResult>.Failure($"Material me ID '{request.MaterialId}' nuk u gjet.");
        }

        // Merr EmployeeId nga JWT token nëse nuk është specifikuar
        var employeeId = request.EmployeeId;
        if (!employeeId.HasValue)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                employeeId = userId;
            }
        }

        // Llogarit TotalAmount
        decimal? totalAmount = null;
        if (request.UnitPrice.HasValue)
        {
            totalAmount = request.UnitPrice.Value * request.Quantity;
        }
        else if (material.PurchasePrice.HasValue)
        {
            totalAmount = material.PurchasePrice.Value * request.Quantity;
        }

        // Krijo TransactionNumber
        var transactionTypePrefix = request.TransactionType == StockTransactionType.In ? "IN" : "OUT";
        var transactionNumber = $"MAT-{transactionTypePrefix}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

        // Krijo StockTransaction
        var stockTransaction = new StockTransaction
        {
            Id = Guid.NewGuid(),
            TransactionNumber = transactionNumber,
            TransactionType = request.TransactionType,
            MaterialId = request.MaterialId,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice ?? material.PurchasePrice,
            TotalAmount = totalAmount,
            TransactionDate = DateTime.UtcNow,
            Reason = request.Reason ?? (request.TransactionType == StockTransactionType.In ? "Stock In - Manual Entry" : "Stock Out - Manual Entry"),
            ReferenceDocument = request.ReferenceDocument,
            Notes = request.Notes,
            EmployeeId = employeeId,
            CreatedAt = DateTime.UtcNow
        };

        await _context.StockTransactions.AddAsync(stockTransaction, cancellationToken);

        // Përditëso StockQuantity të Material
        var oldStockQuantity = material.StockQuantity;
        if (request.TransactionType == StockTransactionType.In)
        {
            material.StockQuantity += request.Quantity;
        }
        else // Out
        {
            if (material.StockQuantity < request.Quantity)
            {
                return Result<CreateStockTransactionResult>.Failure(
                    $"Stock i disponueshëm ({material.StockQuantity} {material.Unit}) është më pak se sasia e kërkuar ({request.Quantity} {material.Unit}).");
            }
            material.StockQuantity -= request.Quantity;
        }
        
        material.UpdatedAt = DateTime.UtcNow;
        _context.Materials.Update(material);

        await _context.SaveChangesAsync(cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "StockTransaction",
            entityId: stockTransaction.Id.ToString(),
            action: "Create",
            description: $"StockTransaction '{transactionNumber}' u krijua. Material: '{material.Name}', Sasia: {request.Quantity} {material.Unit}, Lloji: {request.TransactionType}",
            newValues: new
            {
                stockTransaction.TransactionNumber,
                stockTransaction.TransactionType,
                stockTransaction.Quantity,
                MaterialId = material.Id,
                MaterialName = material.Name,
                OldStockQuantity = oldStockQuantity,
                NewStockQuantity = material.StockQuantity
            },
            oldValues: null,
            cancellationToken: cancellationToken
        );

        var result = new CreateStockTransactionResult(
            TransactionId: stockTransaction.Id,
            TransactionNumber: stockTransaction.TransactionNumber,
            Message: $"StockTransaction u krijua me sukses. Stock i ri: {material.StockQuantity} {material.Unit}"
        );

        return Result<CreateStockTransactionResult>.Success(result);
    }
}
