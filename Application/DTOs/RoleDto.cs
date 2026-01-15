namespace Application.DTOs;

/// <summary>
/// DTO për Role entity për API responses.
/// </summary>
public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
