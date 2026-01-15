using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Domain.Interfaces.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

/// <summary>
/// Handler për GetAllMaterialsQuery.
/// </summary>
public class GetAllMaterialsHandler : IRequestHandler<GetAllMaterialsQuery, Result<List<MaterialDto>>>
{
    private readonly IMaterialRepository _materialRepository;
    private readonly Infrastruction.dbContext.ApplicationDbContext _context;

    public GetAllMaterialsHandler(
        IMaterialRepository materialRepository,
        Infrastruction.dbContext.ApplicationDbContext context)
    {
        _materialRepository = materialRepository;
        _context = context;
    }

    public async Task<Result<List<MaterialDto>>> Handle(GetAllMaterialsQuery request, CancellationToken cancellationToken)
    {
        var materials = await _context.Materials
            .Include(m => m.Category)
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);

        var materialDtos = materials.Select(m => new MaterialDto
        {
            Id = m.Id,
            Code = m.Code,
            Name = m.Name,
            Description = m.Description,
            CategoryId = m.CategoryId,
            CategoryName = m.Category?.Name,
            CategoryCodePrefix = m.Category?.CodePrefix,
            Unit = m.Unit,
            PurchasePrice = m.PurchasePrice,
            StockQuantity = m.StockQuantity,
            MinimumStockLevel = m.MinimumStockLevel,
            Supplier = m.Supplier,
            StorageLocation = m.StorageLocation,
            IsActive = m.IsActive,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt
        }).ToList();

        return Result<List<MaterialDto>>.Success(materialDtos);
    }
}
