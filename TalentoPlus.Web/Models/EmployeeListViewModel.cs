using TalentoPlus.Web.Data.Entity.Enums;

namespace TalentoPlus.Web.Models
{
    public class EmployeeListViewModel
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string FullName => $"{FirstName} {LastName}";

        public string Position { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public EmployeeStatus Status { get; set; }
    }
}
