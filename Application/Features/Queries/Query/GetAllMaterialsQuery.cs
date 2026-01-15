using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

/// <summary>
/// Query për marrjen e të gjitha materialeve.
/// </summary>
public record GetAllMaterialsQuery() : IRequest<Result<List<MaterialDto>>>;
