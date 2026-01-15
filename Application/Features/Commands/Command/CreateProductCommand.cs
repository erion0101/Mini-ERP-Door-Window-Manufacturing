using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Enum;
using MediatR;

namespace Application.Features.Commands.Command;



public record CreateProductCommand(
    string Name,
    ProductCategory Category, // Enum: Door=1, Window=2
    decimal Width, // Në mm
    decimal Height, // Në mm
    string? Description = null,
    GlassType? GlassType = null,
    List<Guid> MaterialIds = null!, // Vetëm ID-të e materialeve, quantity llogaritet automatikisht
    Guid? EmployeeId = null
) : IRequest<Result<CreateProductResult>>;
