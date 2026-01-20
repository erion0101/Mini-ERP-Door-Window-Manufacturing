using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

public record GetAllDepartmentsQuery(bool OnlyActive = true) : IRequest<Result<List<DepartmentDto>>>;

