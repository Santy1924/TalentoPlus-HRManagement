using TalentoPlus.Web.Data;
using TalentoPlus.Web.Models;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Web.Services.Interfaces;
using TalentoPlus.Web.Data.Entity;

namespace TalentoPlus.Web.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
            => await _context.Departments.ToListAsync();

        public async Task<Department?> GetByIdAsync(int id)
            => await _context.Departments.FindAsync(id);

        public async Task AddAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var dep = await GetByIdAsync(id);
            if (dep == null) return;

            _context.Departments.Remove(dep);
            await _context.SaveChangesAsync();
        }

        public async Task<Department?> GetByNameAsync(string name)
        {
            return await _context.Departments.FirstOrDefaultAsync(d => d.Name == name);
        }
    }
}
