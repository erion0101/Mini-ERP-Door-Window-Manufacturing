using Domain.Interfaces.Repository;
using Domain.Entites;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastruction.Repository;

/// <summary>
/// Repository implementation për Material entity operations.
/// </summary>
public class MaterialRepository : IMaterialRepository
{
    private readonly ApplicationDbContext _context;

    public MaterialRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Material?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<Material?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .FirstOrDefaultAsync(m => m.Code == code, cancellationToken);
    }

    public async Task<IEnumerable<Material>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Material> CreateAsync(Material material, CancellationToken cancellationToken = default)
    {
        material.CreatedAt = DateTime.UtcNow;
        await _context.Materials.AddAsync(material, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return material;
    }

    public async Task<Material> UpdateAsync(Material material, CancellationToken cancellationToken = default)
    {
        material.UpdatedAt = DateTime.UtcNow;
        _context.Materials.Update(material);
        await _context.SaveChangesAsync(cancellationToken);
        return material;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var material = await GetByIdAsync(id, cancellationToken);
        if (material == null)
            return false;

        _context.Materials.Remove(material);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .AnyAsync(m => m.Code == code, cancellationToken);
    }
}
