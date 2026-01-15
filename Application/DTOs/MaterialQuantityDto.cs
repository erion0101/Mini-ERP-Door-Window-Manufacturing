using System.Text.Json.Serialization;

namespace Application.DTOs;

/// <summary>
/// DTO për material me sasinë e nevojshme (përdoret internalisht).
/// </summary>
public record MaterialQuantityDto
{
    public Guid MaterialId { get; init; }
    public decimal Quantity { get; init; }
    public string? Notes { get; init; }
}
