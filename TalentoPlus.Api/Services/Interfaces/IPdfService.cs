using System.Threading.Tasks;
using TalentoPlus.Api.Data.Entity;

namespace TalentoPlus.Api.Services.Interfaces
{
    public interface IPdfService
    {
        Task<byte[]> GenerateEmployeeCvPdfAsync(Employee employee);
    }
}
