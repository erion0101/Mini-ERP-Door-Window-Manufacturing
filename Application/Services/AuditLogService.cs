using System.Security.Claims;
using System.Text.Json;
using Domain.Entites;
using Infrastruction.dbContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;

namespace Application.Services;

/// <summary>
/// Service për audit logging - regjistron veprimet në AuditLogs.
/// </summary>
public class AuditLogService : IAuditLogService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Krijo një audit log entry për një veprim.
    /// </summary>
    public async Task LogActionAsync(
        string entityName,
        string entityId,
        string action,
        string? description = null,
        object? newValues = null,
        object? oldValues = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Merr EmployeeId nga JWT token
            Guid? employeeId = null;
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                employeeId = userId;
            }

            // Merr IP Address dhe User Agent nga HttpContext
            string? ipAddress = null;
            string? userAgent = null;
            if (_httpContextAccessor.HttpContext != null)
            {
                ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString();
                userAgent = _httpContextAccessor.HttpContext.Request.Headers["User-Agent"].ToString();
            }

            // Serializo newValues dhe oldValues në JSON
            string? newValuesJson = null;
            if (newValues != null)
            {
                newValuesJson = JsonSerializer.Serialize(newValues, new JsonSerializerOptions
                {
                    WriteIndented = false,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }

            string? oldValuesJson = null;
            if (oldValues != null)
            {
                oldValuesJson = JsonSerializer.Serialize(oldValues, new JsonSerializerOptions
                {
                    WriteIndented = false,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }

            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                EmployeeId = employeeId,
                EntityName = entityName,
                EntityId = entityId,
                Action = action,
                Description = description,
                NewValues = newValuesJson,
                OldValues = oldValuesJson,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Timestamp = DateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(auditLog, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            // Nëse audit logging dështon, nuk duhet të ndikojë në operacionin kryesor
            // Log error në logger nëse është e nevojshme
        }
    }
}
