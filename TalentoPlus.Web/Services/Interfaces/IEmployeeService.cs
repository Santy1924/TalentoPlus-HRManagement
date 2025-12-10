using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Services.Interfaces;
using TalentoPlus.Web.Models;

namespace TalentoPlus.Web.Services.Interfaces
{
   public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task<Employee?> GetByDocumentAsync(string document);
    }
}
