using Application.PipelineBehaviors;
using MediatR;
using Application.DTOs;

namespace Application.Features.Commands.Command;

/// <summary>
/// Command për krijimin e një Customer të ri.
/// </summary>
public record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber = null,
    string? Address = null,
    string? CompanyName = null
) : IRequest<Result<CreateCustomerResult>>;
