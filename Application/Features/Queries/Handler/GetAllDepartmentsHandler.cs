using Application.DTOs;
using Application.Features.Queries.Query;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.Handler;

public class GetAllDepartmentsHandler : IRequestHandler<GetAllDepartmentsQuery, Result<List<DepartmentDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetAllDepartmentsHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<DepartmentDto>>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Departments.AsQueryable();
        if (request.OnlyActive)
        {
            query = query.Where(d => d.IsActive);
        }

        var departments = await query
            .OrderBy(d => d.Code)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Code = d.Code,
                Name = d.Name,
                IsActive = d.IsActive
            })
            .ToListAsync(cancellationToken);

        return Result<List<DepartmentDto>>.Success(departments);
    }
}

