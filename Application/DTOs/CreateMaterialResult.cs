namespace Application.DTOs;

/// <summary>
/// DTO për rezultatin e krijimit të Material.
/// </summary>
public record CreateMaterialResult(
    Guid MaterialId,
    string Code,
    string Name,
    string Message
);
