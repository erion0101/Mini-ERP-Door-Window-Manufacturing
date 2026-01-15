using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Queries.Query;

/// <summary>
/// Query për marrjen e të gjitha userave (employees).
/// </summary>
public record GetAllUsersQuery() : IRequest<Result<List<UserDto>>>;
