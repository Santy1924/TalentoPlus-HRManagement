using Microsoft.EntityFrameworkCore;
using TalentoPlus.Api.Data.Entity;

namespace TalentoPlus.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
