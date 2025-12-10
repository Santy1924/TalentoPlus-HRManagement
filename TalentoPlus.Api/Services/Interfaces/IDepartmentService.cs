using System.Collections.Generic;
using System.Threading.Tasks;
using TalentoPlus.Api.Data.Entity;

namespace TalentoPlus.Api.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
    }
}
