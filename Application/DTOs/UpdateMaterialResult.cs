namespace Application.DTOs;

/// <summary>
/// DTO për rezultatin e përditësimit të Material.
/// </summary>
public record UpdateMaterialResult(
    Guid MaterialId,
    string Code,
    string Name,
    string Message
);
