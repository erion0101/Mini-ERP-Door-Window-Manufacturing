using Domain.Entites;
using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Text;

namespace Application.Services.IService
{
    public interface IJwtService
    {
        string GenerateToken(Employee employee, IList<string> roles);
        string GenerateRefreshToken();
        Task<AuthResult> RefreshTokenAsync();
    }
}