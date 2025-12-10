using Microsoft.EntityFrameworkCore;
using TalentoPlus.Web.Data;
using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Repository.Interfaces;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
        => await _context.Employees.Include(x => x.Department).ToListAsync();

    public async Task<Employee?> GetByIdAsync(int id)
        => await _context.Employees.Include(x => x.Department)
                                   .FirstOrDefaultAsync(x => x.Id == id);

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
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Employees.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Employee?> GetByDocumentAsync(string document)
    {
        return await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Document == document);
    }
}
