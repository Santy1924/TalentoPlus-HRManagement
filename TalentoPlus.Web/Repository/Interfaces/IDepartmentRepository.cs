using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Repository.Interfaces;

namespace TalentoPlus.Web.Repository.Interfaces;

public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task AddAsync(Department department);
    Task UpdateAsync(Department department);
    Task DeleteAsync(int id);
    Task<Department?> GetByNameAsync(string name);
}
