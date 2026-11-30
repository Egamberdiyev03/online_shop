using Application.DTOs.Auth;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ITokenService
    {
        AuthResponseDto GenerateToken(User user);
        string GenerateRefreshToken();
        string HashToken(string token);
    }
}
