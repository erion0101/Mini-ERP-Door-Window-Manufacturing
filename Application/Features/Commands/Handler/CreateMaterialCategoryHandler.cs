using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;
using MaterialCategoryEntity = Domain.Entites.MaterialCategory;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateMaterialCategoryCommand - krijon MaterialCategory të re.
/// </summary>
public class CreateMaterialCategoryHandler : IRequestHandler<CreateMaterialCategoryCommand, Result<CreateMaterialCategoryResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public CreateMaterialCategoryHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateMaterialCategoryResult>> Handle(CreateMaterialCategoryCommand request, CancellationToken cancellationToken)
    {
        var existingCategoryByName = await _context.MaterialCategories
            .FirstOrDefaultAsync(c => c.Name.ToUpperInvariant() == request.Name.ToUpperInvariant(), cancellationToken);
        
        if (existingCategoryByName != null)
        {
            return Result<CreateMaterialCategoryResult>.Failure($"MaterialCategory me emër '{request.Name}' ekziston tashmë.");
        }

        // Validim: Kontrollo nëse MaterialCategory me të njëjtin CodePrefix ekziston
        var existingCategoryByPrefix = await _context.MaterialCategories
            .FirstOrDefaultAsync(c => c.CodePrefix.ToUpperInvariant() == request.CodePrefix.ToUpperInvariant(), cancellationToken);
        
        if (existingCategoryByPrefix != null)
        {
            return Result<CreateMaterialCategoryResult>.Failure($"MaterialCategory me CodePrefix '{request.CodePrefix}' ekziston tashmë.");
        }

        // Krijo MaterialCategory të re
        var category = new MaterialCategoryEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            CodePrefix = request.CodePrefix.ToUpperInvariant(), // Normalizo në uppercase
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MaterialCategories.AddAsync(category, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "MaterialCategory",
            entityId: category.Id.ToString(),
            action: "Create",
            description: $"MaterialCategory '{category.Name}' u krijua me CodePrefix '{category.CodePrefix}'",
            newValues: new
            {
                Id = category.Id,
                Name = category.Name,
                CodePrefix = category.CodePrefix,
                Description = category.Description,
                IsActive = category.IsActive
            },
            cancellationToken: cancellationToken);

        var result = new CreateMaterialCategoryResult(
            CategoryId: category.Id,
            Name: category.Name,
            CodePrefix: category.CodePrefix,
            Message: $"MaterialCategory '{category.Name}' u krijua me sukses me CodePrefix '{category.CodePrefix}'."
        );

        return Result<CreateMaterialCategoryResult>.Success(result);
    }
}
