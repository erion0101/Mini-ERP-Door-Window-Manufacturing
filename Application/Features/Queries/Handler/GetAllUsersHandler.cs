using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Domain.Entites;

namespace Application.Features.Queries.Handler;

/// <summary>
/// Handler për GetAllUsersQuery.
/// </summary>
public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, Result<List<UserDto>>>
{
    private readonly UserManager<Employee> _userManager;

    public GetAllUsersHandler(UserManager<Employee> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<List<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userManager.Users
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync(cancellationToken);

        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            userDtos.Add(new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Salary = user.Salary,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                Roles = roles.ToList()
            });
        }

        return Result<List<UserDto>>.Success(userDtos);
    }
}
