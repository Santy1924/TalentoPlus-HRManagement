using System.Collections.Generic;

namespace TalentoPlus.Api.Data.Entity
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Relación 1 a muchos → un departamento tiene varios empleados
        public ICollection<Employee>? Employees { get; set; }
    }
}
