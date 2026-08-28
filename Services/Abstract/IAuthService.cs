using System.Security.Claims;
using Task6.Entities;

namespace Task6.Services.Abstract
{
    public interface IAuthService
    {
        Task<string> GenerateToken(ApplicationUser user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
