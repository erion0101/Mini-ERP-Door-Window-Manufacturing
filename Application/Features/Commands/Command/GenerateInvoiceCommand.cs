using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;

namespace Application.Features.Commands.Command;

public record GenerateInvoiceCommand(
    Guid OrderId,
    DateTime? DueDate = null,
    string? Notes = null
) : IRequest<Result<GenerateInvoiceResult>>;

