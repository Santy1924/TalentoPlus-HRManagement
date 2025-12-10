using System.Security.Claims;
using System.Threading.Tasks;
using TalentoPlus.Api.Data.Entity;

namespace TalentoPlus.Api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string?> AuthenticateEmployeeAsync(string document, string email, string password);
        string GenerateJwtToken(Employee employee);
        int? GetEmployeeIdFromToken(ClaimsPrincipal user);
    }
}
