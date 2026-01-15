using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Infrastruction.dbContext;

namespace Application.Features.Queries.Handler;

/// <summary>
/// Handler për GetAllAuditLogsQuery.
/// </summary>
public class GetAllAuditLogsHandler : IRequestHandler<GetAllAuditLogsQuery, Result<List<AuditLogDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetAllAuditLogsHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<AuditLogDto>>> Handle(GetAllAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var auditLogs = await _context.AuditLogs
            .Include(a => a.Employee)
            .OrderByDescending(a => a.Timestamp)
            .Take(1000) // Limit to last 1000 entries for performance
            .ToListAsync(cancellationToken);

        var auditLogDtos = auditLogs.Select(a => new AuditLogDto
        {
            Id = a.Id,
            EmployeeId = a.EmployeeId,
            EmployeeName = a.Employee != null ? $"{a.Employee.FirstName} {a.Employee.LastName}".Trim() : null,
            EmployeeEmail = a.Employee?.Email,
            EntityName = a.EntityName,
            EntityId = a.EntityId,
            Action = a.Action,
            Description = a.Description,
            OldValues = a.OldValues,
            NewValues = a.NewValues,
            IpAddress = a.IpAddress,
            UserAgent = a.UserAgent,
            Timestamp = a.Timestamp
        }).ToList();

        return Result<List<AuditLogDto>>.Success(auditLogDtos);
    }
}
