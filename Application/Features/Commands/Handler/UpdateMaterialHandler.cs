using Application.Features.Commands.Command;
using Application.DTOs;
using Domain.Interfaces.Repository;
using Application.PipelineBehaviors;
using Application.Services.IService;
using Domain.Entites;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Application.Features.Commands.Handler;

public class UpdateMaterialHandler : IRequestHandler<UpdateMaterialCommand, Result<UpdateMaterialResult>>
{
    private readonly IMaterialRepository _materialRepository;
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateMaterialHandler(
        IMaterialRepository materialRepository,
        ApplicationDbContext context,
        IAuditLogService auditLogService,
        IHttpContextAccessor httpContextAccessor)
    {
        _materialRepository = materialRepository;
        _context = context;
        _auditLogService = auditLogService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<UpdateMaterialResult>> Handle(UpdateMaterialCommand request, CancellationToken cancellationToken)
    {
        // Merr Material ekzistues
        var material = await _materialRepository.GetByIdAsync(request.MaterialId, cancellationToken);
        if (material == null)
        {
            return Result<UpdateMaterialResult>.Failure($"Material me ID '{request.MaterialId}' nuk u gjet.");
        }

        // Ruaj vlerat e vjetra për audit log
        var oldValues = new
        {
            material.Name,
            material.Description,
            material.CategoryId,
            material.Unit,
            material.PurchasePrice,
            material.MinimumStockLevel,
            material.Supplier,
            material.StorageLocation,
            material.IsActive
        };

        // Përditëso vetëm fushat që janë të specifikuara
        if (request.Name != null)
            material.Name = request.Name;

        if (request.Description != null)
            material.Description = request.Description;

        if (request.CategoryId.HasValue)
        {
            // Kontrollo nëse MaterialCategory ekziston
            var category = await _context.MaterialCategories
                .FirstOrDefaultAsync(c => c.Id == request.CategoryId.Value, cancellationToken);
            
            if (category == null)
            {
                return Result<UpdateMaterialResult>.Failure($"MaterialCategory me ID '{request.CategoryId.Value}' nuk u gjet.");
            }
            
            material.CategoryId = request.CategoryId.Value;
        }

        if (request.Unit != null)
            material.Unit = request.Unit;

        if (request.PurchasePrice.HasValue)
            material.PurchasePrice = request.PurchasePrice.Value;

        if (request.MinimumStockLevel.HasValue)
            material.MinimumStockLevel = request.MinimumStockLevel.Value;

        if (request.Supplier != null)
            material.Supplier = request.Supplier;

        if (request.StorageLocation != null)
            material.StorageLocation = request.StorageLocation;

        if (request.IsActive.HasValue)
            material.IsActive = request.IsActive.Value;

        material.UpdatedAt = DateTime.UtcNow;

        // Ruaj Material në databazë
        var updatedMaterial = await _materialRepository.UpdateAsync(material, cancellationToken);

        // Krijo audit log
        var newValues = new
        {
            updatedMaterial.Name,
            updatedMaterial.Description,
            updatedMaterial.CategoryId,
            updatedMaterial.Unit,
            updatedMaterial.PurchasePrice,
            updatedMaterial.MinimumStockLevel,
            updatedMaterial.Supplier,
            updatedMaterial.StorageLocation,
            updatedMaterial.IsActive
        };

        await _auditLogService.LogActionAsync(
            entityName: "Material",
            entityId: updatedMaterial.Id.ToString(),
            action: "Update",
            description: $"Material '{updatedMaterial.Name}' u përditësua",
            newValues: newValues,
            oldValues: oldValues,
            cancellationToken: cancellationToken
        );

        var result = new UpdateMaterialResult(
            MaterialId: updatedMaterial.Id,
            Code: updatedMaterial.Code,
            Name: updatedMaterial.Name,
            Message: $"Material '{updatedMaterial.Name}' u përditësua me sukses."
        );

        return Result<UpdateMaterialResult>.Success(result);
    }
}
