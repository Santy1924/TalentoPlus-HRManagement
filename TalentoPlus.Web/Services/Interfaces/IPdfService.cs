using System.Threading.Tasks;
using TalentoPlus.Web.Data.Entity;

namespace TalentoPlus.Web.Services.Interfaces
{
    public interface IPdfService
    {
        Task<byte[]> GenerateEmployeeCvPdfAsync(Employee employee);
    }
}
