using Domain.Entites;

namespace Domain.Interfaces.Repository;

/// <summary>
/// Repository interface për Material entity operations.
/// </summary>
public interface IMaterialRepository
{
    Task<Material?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Material?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<Material>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Material> CreateAsync(Material material, CancellationToken cancellationToken = default);
    Task<Material> UpdateAsync(Material material, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);
}
