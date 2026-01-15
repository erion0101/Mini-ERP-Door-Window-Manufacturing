using Application.Features.Commands.Command;
using Application.DTOs;
using Application.PipelineBehaviors;
using Domain.Entites;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateCustomerCommand.
/// </summary>
public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Result<CreateCustomerResult>>
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public CreateCustomerHandler(ApplicationDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateCustomerResult>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        // Kontrollo nëse Customer me të njëjtin Email ekziston
        var existingCustomer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == request.Email, cancellationToken);

        if (existingCustomer != null)
        {
            return Result<CreateCustomerResult>.Failure($"Customer me Email '{request.Email}' ekziston tashmë.");
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = $"{request.FirstName} {request.LastName}".Trim(),
            Email = request.Email,
            PhoneNumber = request.PhoneNumber ?? string.Empty,
            Address = request.Address ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync(cancellationToken);

            // Krijo audit log
            await _auditLogService.LogActionAsync(
                entityName: "Customer",
                entityId: customer.Id.ToString(),
                action: "Create",
                description: $"Customer '{customer.Name}' u krijua",
                newValues: new
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Email = customer.Email,
                    PhoneNumber = customer.PhoneNumber
                },
                cancellationToken: cancellationToken);

            var result = new CreateCustomerResult(
                CustomerId: customer.Id,
                CustomerName: customer.Name,
                Message: $"Customer '{customer.Name}' u krijua me sukses."
            );

            return Result<CreateCustomerResult>.Success(result);
    }
}
