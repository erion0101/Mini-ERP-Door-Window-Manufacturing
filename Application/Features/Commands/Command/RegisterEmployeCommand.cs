using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.PipelineBehaviors;
using MediatR;
using Application.DTOs;
namespace Application.Features.Commands.Command
{
    public record RegisterEmployeCommand
    (
        string FirstName, 
        string LastName, 
        string Email, 
        string Password,
        string Address,
        decimal Salary,
        string PhoneNumber,
        Guid RoleId
    ) : IRequest<Result<AuthResult>>;

}