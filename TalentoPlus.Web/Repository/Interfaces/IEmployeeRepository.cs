using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Repository.Interfaces;

namespace TalentoPlus.Web.Repository.Interfaces;   

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(int id);
    Task<Employee?> GetByDocumentAsync(string document);
}
