using Application.Features.Commands.Command;
using Application.DTOs;
using Domain.Interfaces.Repository;
using Application.PipelineBehaviors;
using Domain.Entites;
using Domain.Enum;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;
using MaterialCategoryEntity = Domain.Entites.MaterialCategory;

namespace Application.Features.Commands.Handler;

public class CreateMaterialHandler : IRequestHandler<CreateMaterialCommand, Result<CreateMaterialResult>>
{
    private readonly IMaterialRepository _materialRepository;
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public CreateMaterialHandler(
        IMaterialRepository materialRepository, 
        ApplicationDbContext context,
        IAuditLogService auditLogService)
    {
        _materialRepository = materialRepository;
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateMaterialResult>> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
    {
        // Kontrollo nëse Material me të njëjtin Code ekziston
        var existingMaterial = await _materialRepository.GetByCodeAsync(request.Code, cancellationToken);
        if (existingMaterial != null)
        {
            return Result<CreateMaterialResult>.Failure($"Material me Code '{request.Code}' ekziston tashmë.");
        }

        // Kontrollo nëse MaterialCategory ekziston
        var category = await _context.MaterialCategories
            .FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);
        
        if (category == null)
        {
            return Result<CreateMaterialResult>.Failure($"MaterialCategoryEntity me ID '{request.CategoryId}' nuk u gjet.");
        }

        // Validim: Kontrollo që Code fillon me MAT-{CodePrefix}-
        var expectedCodePrefix = $"MAT-{category.CodePrefix}-";
        if (!request.Code.StartsWith(expectedCodePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return Result<CreateMaterialResult>.Failure(
                $"Material Code '{request.Code}' nuk ka format të saktë. Duhet të fillojë me '{expectedCodePrefix}' (bazuar në kategori '{category.Name}')");
        }

        // Krijo Material të ri
        var material = new Material
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            CategoryId = request.CategoryId,
            Unit = request.Unit,
            PurchasePrice = request.PurchasePrice,
            StockQuantity = request.StockQuantity,
            MinimumStockLevel = request.MinimumStockLevel,
            Supplier = request.Supplier,
            StorageLocation = request.StorageLocation,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Ruaj Material në databazë
        var createdMaterial = await _materialRepository.CreateAsync(material, cancellationToken);

        // Nëse ka StockQuantity > 0, krijo StockTransaction me TransactionType = In
        if (request.StockQuantity > 0)
        {
            var transactionNumber = $"MAT-IN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            
            var stockTransaction = new StockTransaction
            {
                Id = Guid.NewGuid(),
                TransactionNumber = transactionNumber,
                TransactionType = StockTransactionType.In,
                MaterialId = createdMaterial.Id,
                Quantity = request.StockQuantity,
                UnitPrice = request.PurchasePrice,
                TotalAmount = request.PurchasePrice.HasValue 
                    ? request.PurchasePrice.Value * request.StockQuantity 
                    : null,
                TransactionDate = DateTime.UtcNow,
                Reason = "Initial Stock - Material Creation",
                ReferenceDocument = null,
                Notes = $"Stock initial për Material '{createdMaterial.Name}' me Code '{createdMaterial.Code}'",
                EmployeeId = request.EmployeeId, // Nëse EmployeeId është në command
                CreatedAt = DateTime.UtcNow
            };

            await _context.StockTransactions.AddAsync(stockTransaction, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "Material",
            entityId: createdMaterial.Id.ToString(),
            action: "Create",
            description: $"Material '{createdMaterial.Name}' (Code: {createdMaterial.Code}) u krijua. Category: {category.Name}, Stock: {request.StockQuantity} {request.Unit}",
            newValues: new
            {
                Id = createdMaterial.Id,
                Code = createdMaterial.Code,
                Name = createdMaterial.Name,
                CategoryId = createdMaterial.CategoryId,
                CategoryName = category.Name,
                Unit = createdMaterial.Unit,
                StockQuantity = createdMaterial.StockQuantity,
                PurchasePrice = createdMaterial.PurchasePrice,
                MinimumStockLevel = createdMaterial.MinimumStockLevel
            },
            cancellationToken: cancellationToken);

        var result = new CreateMaterialResult(
            MaterialId: createdMaterial.Id,
            Code: createdMaterial.Code,
            Name: createdMaterial.Name,
            Message: $"Material '{createdMaterial.Name}' u krijua me sukses.{(request.StockQuantity > 0 ? $" StockTransaction u krijua për {request.StockQuantity} {request.Unit}." : "")}"
        );

        return Result<CreateMaterialResult>.Success(result);
    }
}
