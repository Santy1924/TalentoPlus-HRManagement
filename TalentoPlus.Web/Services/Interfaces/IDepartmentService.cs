using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Services.Interfaces;
using TalentoPlus.Web.Models;

namespace TalentoPlus.Web.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task AddAsync(Department department);
        Task UpdateAsync(Department department);
        Task DeleteAsync(int id);
        Task<Department?> GetByNameAsync(string name);
    }   
}
