using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

/// <summary>
/// Query për marrjen e të gjitha audit logs.
/// </summary>
public record GetAllAuditLogsQuery() : IRequest<Result<List<AuditLogDto>>>;
