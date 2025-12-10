using System.Collections.Generic;
using System.Threading.Tasks;
using TalentoPlus.Api.Data.Entity;

namespace TalentoPlus.Api.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> GetByDocumentAndEmailAsync(string document, string email);
        Task<Employee> CreateAsync(Employee employee);
        Task<IEnumerable<Employee>> GetAllAsync();
    }
}
