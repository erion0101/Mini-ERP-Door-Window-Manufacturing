namespace Application.Services.IService;

/// <summary>
/// Interface për audit logging service - regjistron veprimet në AuditLogs.
/// </summary>
public interface IAuditLogService
{
    /// <summary>
    /// Krijo një audit log entry për një veprim.
    /// </summary>
    Task LogActionAsync(
        string entityName,
        string entityId,
        string action,
        string? description = null,
        object? newValues = null,
        object? oldValues = null,
        CancellationToken cancellationToken = default);
}
