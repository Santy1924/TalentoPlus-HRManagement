using TalentoPlus.Web.Data;
using TalentoPlus.Web.Models;
using TalentoPlus.Web.Services.Interfaces;
using TalentoPlus.Web.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace TalentoPlus.Web.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
            => await _context.Employees.Include(d => d.Department).ToListAsync();

        public async Task<Employee?> GetByIdAsync(int id)
            => await _context.Employees.Include(d => d.Department).FirstOrDefaultAsync(e => e.Id == id);

        public async Task AddAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var emp = await GetByIdAsync(id);
            if (emp == null) return;

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
        }

        public async Task<Employee?> GetByDocumentAsync(string document)
        {
            return await _context.Employees.Include(d => d.Department).FirstOrDefaultAsync(e => e.Document == document);
        }
    }
}
