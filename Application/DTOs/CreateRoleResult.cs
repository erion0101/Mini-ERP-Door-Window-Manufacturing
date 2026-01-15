namespace Application.DTOs;

/// <summary>
/// Result DTO për CreateRole command.
/// </summary>
public record CreateRoleResult(
    Guid RoleId,
    string RoleName,
    string Message
);
